using System.Globalization;
using System.Text;
using FoodHub.Domain.Common;

namespace FoodHub.Domain.Entities;

public class Restaurant
{
    public const int MaxSlugLength = 180;
    private readonly List<MenuItem> _menuItems = [];

    private Restaurant() { }

    public Restaurant(RestaurantOwner owner, string name, string address)
    {
        OwnerId = owner.Id;
        Owner = owner;
        Name = Guard.NotBlank(name, "Tên quán", 150);
        Address = Guard.NotBlank(address, "Địa chỉ quán", 250);
        Slug = BuildSlug(Name);
        IsOpen = true;
    }

    public Guid Id { get; private set; } = Guid.NewGuid(); 
    public string Name { get; private set; } = string.Empty; 
    public string Slug { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public bool IsOpen { get; private set; }

    public Guid OwnerId { get; private set; } 
    public RestaurantOwner Owner { get; private set; } = null!;

    public IReadOnlyCollection<MenuItem> MenuItems => _menuItems.AsReadOnly(); 

    public static string BuildSlug(string name) 
    {
        var normalized = name.Normalize(NormalizationForm.FormD); 
        var sb = new StringBuilder(normalized.Length);

        foreach (var ch in normalized)
        { 
            if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark)
                continue;

            var mapped = MapVietnameseChar(char.ToLowerInvariant(ch));
            if (mapped is (>= 'a' and <= 'z') or (>= '0' and <= '9'))
                sb.Append(mapped);
            else if (sb.Length > 0 && sb[^1] != '-')
                sb.Append('-');
        }

        var slug = sb.ToString().TrimEnd('-');
        if (string.IsNullOrEmpty(slug))
            return "quan-an"; 

        return slug.Length > MaxSlugLength                                                                   
            ? slug[..MaxSlugLength].TrimEnd('-')                                                             
            : slug;
    }

    private static char MapVietnameseChar(char ch) => ch switch
    {
        'à' or 'á' or 'ả' or 'ã' or 'ạ' or 'ă' or 'ằ' or 'ắ' or 'ẳ' or 'ẵ' or 'ặ'
            or 'â' or 'ầ' or 'ấ' or 'ẩ' or 'ẫ' or 'ậ' => 'a',
        'è' or 'é' or 'ẻ' or 'ẽ' or 'ẹ' or 'ê' or 'ề' or 'ế' or 'ể' or 'ễ' or 'ệ' => 'e',                    
        'ì' or 'í' or 'ỉ' or 'ĩ' or 'ị' => 'i',
        'ò' or 'ó' or 'ỏ' or 'õ' or 'ọ' or 'ô' or 'ồ' or 'ố' or 'ổ' or 'ỗ' or 'ộ'
            or 'ơ' or 'ờ' or 'ớ' or 'ở' or 'ỡ' or 'ợ' => 'o',
        'ù' or 'ú' or 'ủ' or 'ũ' or 'ụ' or 'ư' or 'ừ' or 'ứ' or 'ử' or 'ữ' or 'ự' => 'u',
        'ỳ' or 'ý' or 'ỷ' or 'ỹ' or 'ỵ' => 'y',
        'đ' => 'd',
        _ => ch
    };

    public void AppendShortGuidSuffix(string? shortGuid = null)
    {
        var suffix = string.IsNullOrWhiteSpace(shortGuid)
            ? Guid.NewGuid().ToString("N")[..6]
            : shortGuid.Trim().ToLowerInvariant();
        var baseSlug = BuildSlug(Name);
        var maxBaseLen = MaxSlugLength - suffix.Length - 1;
        if (baseSlug.Length > maxBaseLen)
            baseSlug = baseSlug[..maxBaseLen].TrimEnd('-');

        Slug = string.IsNullOrEmpty(baseSlug) ? suffix : $"{baseSlug}-{suffix}";
    }

    public void Open() => IsOpen = true;
    public void Close() => IsOpen = false;

    public MenuItem AddMenuItem(string name, decimal price)
    {
        var item = new MenuItem(this, name, price);
        _menuItems.Add(item);
        return item;
    }
}