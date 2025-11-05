using Xunit;
using Moq;
using MoneifApi.Application.Services;
using MoneifApi.Application.Interfaces;
using MoneifApi.Application.DTOs;
using MoneifApi.Domain.Entities;
using MoneifApi.Domain.Enums;

namespace MoneifApi.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _mockUserRepository;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _mockUserRepository = new Mock<IUserRepository>();
        _authService = new AuthService(_mockUserRepository.Object);
    }

    [Theory]
    [InlineData("MONEIF2025")]
    [InlineData("ADMIN123")]
    [InlineData("DEMO2025")]
    public async Task ValidateInviteCodeAsync_ValidCodes_ReturnsSuccess(string validCode)
    {
        // Arrange
        var existingUser = new User { Id = "user123", InviteCode = validCode.ToUpper() };
        _mockUserRepository.Setup(x => x.GetByInviteCodeAsync(validCode))
            .ReturnsAsync(existingUser);

        // Act
        var result = await _authService.ValidateInviteCodeAsync(validCode);

        // Assert
        Assert.True(result.Valid);
        Assert.Equal("user123", result.UserId);
        Assert.Null(result.Message);
    }

    [Theory]
    [InlineData("INVALID123")]
    [InlineData("WRONG2025")]
    [InlineData("")]
    [InlineData(" ")]
    public async Task ValidateInviteCodeAsync_InvalidCodes_ReturnsFailure(string invalidCode)
    {
        // Act
        var result = await _authService.ValidateInviteCodeAsync(invalidCode);

        // Assert
        Assert.False(result.Valid);
        Assert.Null(result.UserId);
        Assert.Equal("Código inválido", result.Message);
    }

    [Fact]
    public async Task ValidateInviteCodeAsync_NewValidCode_CreatesUserAndReturnsSuccess()
    {
        // Arrange
        var validCode = "MONEIF2025";
        _mockUserRepository.Setup(x => x.GetByInviteCodeAsync(validCode))
            .ReturnsAsync((User?)null);
        
        var createdUser = new User { Id = "newuser123", InviteCode = validCode };
        _mockUserRepository.Setup(x => x.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync(createdUser);

        // Act
        var result = await _authService.ValidateInviteCodeAsync(validCode);

        // Assert
        Assert.True(result.Valid);
        Assert.Equal("newuser123", result.UserId);
        _mockUserRepository.Verify(x => x.CreateAsync(It.Is<User>(u => u.InviteCode == validCode)), Times.Once);
    }
}