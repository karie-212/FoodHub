using FoodHub.Application.Common;
using FoodHub.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.API.Common;

public static class ProblemResponse
{
    public static ValueTask<bool> WriteAsync(
        HttpContext http,
        IProblemDetailsService problemDetails,
        int status,
        string code,
        string title,
        string detail,
        Exception? ex = null)
    {
        http.Response.StatusCode = status;
        return problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = http,
            Exception = ex,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail,
                Extensions = { ["code"] = code },
            },
        });
    }
}

public class ExceptionHandler(IProblemDetailsService problemDetails, ILogger<ExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception ex, CancellationToken ct)
    {
        var (status, code, title) = ex switch
        {
            DomainException d when d.Code is "ORDER_ALREADY_TAKEN"
                or "SHIPPER_LIMIT_REACHED"
                => (StatusCodes.Status409Conflict, d.Code, "Vi phạm quy tắc nghiệp vụ"),
            DomainException d => (StatusCodes.Status400BadRequest, d.Code, "Vi phạm quy tắc nghiệp vụ"),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "NOT_FOUND", "Không tìm thấy"),
            ForbiddenException => (StatusCodes.Status403Forbidden, "FORBIDDEN", "Không có quyền"),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "UNAUTHORIZED", "Chưa đăng nhập"),
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "CONCURRENT_UPDATE", "Xung đột dữ liệu"),
            DbUpdateException => (StatusCodes.Status409Conflict, "CONSTRAINT_VIOLATION", "Xung đột dữ liệu"),
            BadHttpRequestException => (StatusCodes.Status400BadRequest, "BAD_REQUEST", "Yêu cầu không hợp lệ"),
            _ => (StatusCodes.Status500InternalServerError, "INTERNAL_ERROR", "Lỗi hệ thống"),
        };

        var detail = ex switch
        {
            DbUpdateConcurrencyException => "Dữ liệu vừa được người khác cập nhật, vui lòng tải lại và thử lại.",
            DbUpdateException => "Dữ liệu bị trùng hoặc vừa thay đổi, vui lòng thử lại.",
            _ when status == StatusCodes.Status500InternalServerError => "Đã xảy ra lỗi không mong muốn.",
            _ => ex.Message,
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(ex, "Unhandled exception");

        return await ProblemResponse.WriteAsync(http, problemDetails, status, code, title, detail, ex);
    }
}
