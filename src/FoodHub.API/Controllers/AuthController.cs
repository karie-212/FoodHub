using FoodHub.Application.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FoodHub.API.Controllers;

[Route("api/auth")]
[Tags("0. Tài khoản")]
public class AuthController : ApiControllerBase
{
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [HttpPost("register/customer")]
    [EndpointSummary("Đăng ký tài khoản khách hàng (trả access + refresh token)")]
    public async Task<ActionResult<AuthResult>> RegisterCustomer(
        RegisterCustomerCommand cmd, [FromServices] RegisterCustomerCommandHandler handler, CancellationToken ct) =>
        Ok(await handler.HandleAsync(cmd, ct));

    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [HttpPost("register/shipper")]
    [EndpointSummary("Đăng ký tài khoản shipper (trả access + refresh token)")]
    public async Task<ActionResult<AuthResult>> RegisterShipper(
        RegisterShipperCommand cmd, [FromServices] RegisterShipperCommandHandler handler, CancellationToken ct) =>
        Ok(await handler.HandleAsync(cmd, ct));

    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [HttpPost("register/restaurant")]
    [EndpointSummary("Đăng ký chủ quán (tạo kèm quán, trả access + refresh token)")]
    public async Task<ActionResult<AuthResult>> RegisterRestaurantOwner(
        RegisterRestaurantOwnerCommand cmd, [FromServices] RegisterRestaurantOwnerCommandHandler handler, CancellationToken ct) =>
        Ok(await handler.HandleAsync(cmd, ct));

    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [HttpPost("login")]
    [EndpointSummary("Đăng nhập và nhận cặp JWT access token + refresh token")]
    public async Task<ActionResult<AuthResult>> Login(
        LoginCommand cmd, [FromServices] LoginCommandHandler handler, CancellationToken ct) =>
        Ok(await handler.HandleAsync(cmd, ct));

    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [HttpPost("refresh")]
    [EndpointSummary("Đổi refresh token lấy cặp token mới (xoay vòng - token cũ hết hiệu lực)")]
    public async Task<ActionResult<AuthResult>> Refresh(
        RefreshCommand cmd, [FromServices] RefreshCommandHandler handler, CancellationToken ct) =>
        Ok(await handler.HandleAsync(cmd, ct));

    [AllowAnonymous]
    [HttpPost("logout")]
    [EndpointSummary("Đăng xuất và thu hồi refresh token")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout(
        LogoutCommand cmd, [FromServices] LogoutCommandHandler handler, CancellationToken ct)
    {
        await handler.HandleAsync(cmd, ct);
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    [EndpointSummary("Lấy thông tin tài khoản hiện tại")]
    public async Task<ActionResult<CurrentUserDto>> GetMe(
        [FromServices] GetCurrentUserQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.HandleAsync(new GetCurrentUserQuery(CurrentUserId), ct));
}
