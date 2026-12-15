using StoreAdmin.Data.Entities;
using StoreAdmin.Services.DTOs;

namespace StoreAdmin.Services.Interfaces;

public interface ITokenService
{
    /// <summary>Генерирует JWT-токен для пользователя.</summary>
    string GenerateToken(User user);
}

public interface IAuthService
{
    /// <summary>Возвращает JWT-токен при успешной аутентификации, иначе null.</summary>
    Task<string?> LoginAsync(LoginDto dto);

    Task<UserDto> RegisterAsync(RegisterDto dto);
}
