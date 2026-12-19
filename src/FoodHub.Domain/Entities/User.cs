using FoodHub.Domain.Common;

namespace FoodHub.Domain.Entities;

public abstract class User
{
    protected User() { } 

    protected User(string fullName, string phone, string passwordHash) 
    {
        FullName = Guard.NotBlank(fullName, "Họ tên", 100);
        Phone = Guard.Phone(phone);
        PasswordHash = Guard.NotBlank(passwordHash, "Mật khẩu");
    } 

    public Guid Id { get; private set; } = Guid.NewGuid(); 
    public string FullName { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;

    public abstract UserRole Role { get; } 
}