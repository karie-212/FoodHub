using FoodHub.Domain.Common;                                                                                 
using FoodHub.Domain.Exceptions;                                                                             
                                                                                                             
namespace FoodHub.Domain.Entities;                                                                           
                                                                                                             
public class RefreshToken                                                                                    
{                                                                                                            
    private RefreshToken() { }                                                                               
                                                                                                             
    public Guid Id { get; private set; } = Guid.NewGuid();                                                   
    public Guid UserId { get; private set; }                                                                 
    public string TokenHash { get; private set; } = string.Empty;                                            
    public DateTime CreatedAt { get; private set; }                                                          
    public DateTime ExpiresAt { get; private set; }                                                          
    public DateTime? RevokedAt { get; private set; }                                                         
                                                                                                             
    public bool IsRevoked => RevokedAt is not null;                                                          
    public bool IsExpired(DateTime utcNow) => utcNow >= ExpiresAt;                                           
    public bool IsActive(DateTime utcNow) => !IsRevoked && !IsExpired(utcNow);                               
                                                                                                             
    public static RefreshToken Create(Guid userId, string tokenHash, DateTime utcNow, TimeSpan lifetime)     
    {                                                                                                        
        if (userId == Guid.Empty)                                                                            
            throw new DomainException("VALIDATION_ERROR", "Định danh người dùng không hợp lệ.");             
        if (lifetime <= TimeSpan.Zero)                                                                       
            throw new DomainException("VALIDATION_ERROR", "Thời hạn refresh token phải lớn hơn 0.");         
                                                                                                             
        return new RefreshToken                                                                              
        {                                                                                                    
            UserId = userId,                                                                                 
            TokenHash = Guard.NotBlank(tokenHash, "TokenHash", 64),                                          
            CreatedAt = utcNow,                                                                              
            ExpiresAt = utcNow.Add(lifetime)                                                                 
        };                                                                                                   
    }                                                                                                        
                                                                                                             
    public void Revoke(DateTime utcNow) => RevokedAt ??= utcNow;                                             
}