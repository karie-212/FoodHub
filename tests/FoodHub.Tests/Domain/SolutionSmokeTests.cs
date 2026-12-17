using FluentAssertions;

namespace FoodHub.Tests.Domain;

/// <summary>
/// Kiểm thử khởi tạo khung giải pháp (Init): đảm bảo solution biên dịch sạch trên CI ngay từ commit đầu tiên.
/// </summary>
public class SolutionSmokeTests
{
    [Fact]
    public void DomainAssembly_LoadsCleanly()
    {
        var assemblyName = typeof(FoodHub.Domain.DomainAssemblyMarker).Assembly.GetName().Name;
        assemblyName.Should().Be("FoodHub.Domain");
    }
}
