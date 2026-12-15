using AutoMapper;
using Microsoft.Extensions.Logging;
using StoreAdmin.Data.Entities;
using StoreAdmin.Repositories.Interfaces;
using StoreAdmin.Services.DTOs;
using StoreAdmin.Services.Interfaces;

namespace StoreAdmin.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepo;
    private readonly ITokenService _tokenService;
    private readonly IMapper _mapper;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepo,
        ITokenService tokenService,
        IMapper mapper,
        ILogger<AuthService> logger)
    {
        _userRepo = userRepo;
        _tokenService = tokenService;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<string?> LoginAsync(LoginDto dto)
    {
        var user = await _userRepo.GetByUsernameAsync(dto.Username);
        if (user is null || !PasswordHasher.Verify(dto.Password, user.PasswordHash))
        {
            _logger.LogWarning("Неудачная попытка входа для пользователя '{Username}'", dto.Username);
            return null;
        }

        _logger.LogInformation("Пользователь '{Username}' вошёл в систему", user.Username);
        return _tokenService.GenerateToken(user);
    }

    public async Task<UserDto> RegisterAsync(RegisterDto dto)
    {
        if (await _userRepo.GetByUsernameAsync(dto.Username) is not null)
            throw new InvalidOperationException("Пользователь с таким именем уже существует");

        var user = new User
        {
            Username = dto.Username,
            PasswordHash = PasswordHasher.Hash(dto.Password),
            Role = string.IsNullOrWhiteSpace(dto.Role) ? "Admin" : dto.Role
        };

        await _userRepo.AddAsync(user);
        await _userRepo.SaveAsync();

        _logger.LogInformation("Зарегистрирован пользователь '{Username}'", user.Username);
        return _mapper.Map<UserDto>(user);
    }
}
