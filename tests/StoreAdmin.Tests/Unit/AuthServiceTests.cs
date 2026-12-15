using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using StoreAdmin.Data.Entities;
using StoreAdmin.Repositories.Interfaces;
using StoreAdmin.Services.DTOs;
using StoreAdmin.Services.Implementations;
using StoreAdmin.Services.Interfaces;
using StoreAdmin.Tests;

namespace StoreAdmin.Tests.Unit;

public class AuthServiceTests
{
    private readonly IMapper _mapper = TestMapper.Instance;

    [Fact]
    public async Task Login_Returns_Token_When_Credentials_Valid()
    {
        var user = new User
        {
            Id = 1,
            Username = "admin",
            PasswordHash = PasswordHasher.Hash("admin123"),
            Role = "Admin"
        };

        var userRepo = new Mock<IUserRepository>();
        userRepo.Setup(r => r.GetByUsernameAsync("admin")).ReturnsAsync(user);

        var tokenService = new Mock<ITokenService>();
        tokenService.Setup(t => t.GenerateToken(user)).Returns("test-token");

        var service = new AuthService(userRepo.Object, tokenService.Object, _mapper, NullLogger<AuthService>.Instance);

        var token = await service.LoginAsync(new LoginDto { Username = "admin", Password = "admin123" });

        Assert.Equal("test-token", token);
    }

    [Fact]
    public async Task Login_Returns_Null_When_Password_Wrong()
    {
        var user = new User
        {
            Id = 1,
            Username = "admin",
            PasswordHash = PasswordHasher.Hash("admin123"),
            Role = "Admin"
        };

        var userRepo = new Mock<IUserRepository>();
        userRepo.Setup(r => r.GetByUsernameAsync("admin")).ReturnsAsync(user);

        var tokenService = new Mock<ITokenService>();
        var service = new AuthService(userRepo.Object, tokenService.Object, _mapper, NullLogger<AuthService>.Instance);

        var token = await service.LoginAsync(new LoginDto { Username = "admin", Password = "wrong-password" });

        Assert.Null(token);
    }
}
