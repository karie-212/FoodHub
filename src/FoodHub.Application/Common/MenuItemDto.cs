using FoodHub.Domain.Entities;

namespace FoodHub.Application.Common;

public record MenuItemDto(Guid Id, string Name, decimal Price, bool IsAvailable);

public static class MenuItemMapping
{
    public static MenuItemDto ToDto(this MenuItem m) => new(m.Id, m.Name, m.Price, m.IsAvailable);
}
