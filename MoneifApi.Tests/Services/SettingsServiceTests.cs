using Xunit;
using Moq;
using MoneifApi.Application.Services;
using MoneifApi.Application.Interfaces;
using MoneifApi.Application.DTOs;
using MoneifApi.Domain.Entities;
using MoneifApi.Domain.Enums;

namespace MoneifApi.Tests.Services;

public class SettingsServiceTests
{
    private readonly Mock<ISettingsRepository> _mockSettingsRepository;
    private readonly SettingsService _settingsService;

    public SettingsServiceTests()
    {
        _mockSettingsRepository = new Mock<ISettingsRepository>();
        _settingsService = new SettingsService(_mockSettingsRepository.Object);
    }

    [Fact]
    public async Task GetSettingsAsync_ExistingSettings_ReturnsSettings()
    {
        // Arrange
        var userId = "user123";
        var existingSettings = new Settings
        {
            Id = "settings123",
            UserId = userId,
            Theme = Theme.Dark,
            Language = "pt-BR",
            NotificationsEnabled = true,
            Currency = "BRL",
            UpdatedAt = DateTime.UtcNow
        };

        _mockSettingsRepository.Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(existingSettings);

        // Act
        var result = await _settingsService.GetSettingsAsync(userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(existingSettings.Id, result.Id);
        Assert.Equal(existingSettings.Theme.ToString(), result.Theme);
        Assert.Equal(existingSettings.Language, result.Language);
        Assert.Equal(existingSettings.NotificationsEnabled, result.NotificationsEnabled);
        Assert.Equal(existingSettings.Currency, result.Currency);
    }

    [Fact]
    public async Task GetSettingsAsync_NoExistingSettings_CreatesDefaultSettings()
    {
        // Arrange
        var userId = "user123";
        _mockSettingsRepository.Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync((Settings?)null);

        var defaultSettings = new Settings
        {
            Id = "newsettings123",
            UserId = userId,
            Theme = Theme.Light,
            Language = "pt-BR",
            NotificationsEnabled = true,
            Currency = "BRL",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _mockSettingsRepository.Setup(x => x.CreateAsync(It.IsAny<Settings>()))
            .ReturnsAsync(defaultSettings);

        // Act
        var result = await _settingsService.GetSettingsAsync(userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Light", result.Theme);
        Assert.Equal("pt-BR", result.Language);
        Assert.True(result.NotificationsEnabled);
        Assert.Equal("BRL", result.Currency);

        // Verify that create was called with default values
        _mockSettingsRepository.Verify(x => x.CreateAsync(It.Is<Settings>(s => 
            s.UserId == userId &&
            s.Theme == Theme.Light &&
            s.Language == "pt-BR" &&
            s.NotificationsEnabled == true &&
            s.Currency == "BRL"
        )), Times.Once);
    }

    [Fact]
    public async Task UpdateSettingsAsync_ValidSettings_ReturnsUpdatedSettings()
    {
        // Arrange
        var userId = "user123";
        var updateDto = new UpdateSettingsDto
        {
            Theme = Theme.Dark,
            Language = "en-US",
            NotificationsEnabled = false,
            Currency = "USD"
        };

        var existingSettings = new Settings
        {
            Id = "settings123",
            UserId = userId,
            Theme = Theme.Light,
            Language = "pt-BR",
            NotificationsEnabled = true,
            Currency = "BRL",
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            UpdatedAt = DateTime.UtcNow.AddDays(-1)
        };

        _mockSettingsRepository.Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(existingSettings);
        _mockSettingsRepository.Setup(x => x.UpdateAsync(It.IsAny<Settings>()))
            .ReturnsAsync(existingSettings);

        // Act
        var result = await _settingsService.UpdateSettingsAsync(userId, updateDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(updateDto.Theme.ToString(), result.Theme);
        Assert.Equal(updateDto.Language, result.Language);
        Assert.Equal(updateDto.NotificationsEnabled, result.NotificationsEnabled);
        Assert.Equal(updateDto.Currency, result.Currency);

        // Verify update was called with correct values
        _mockSettingsRepository.Verify(x => x.UpdateAsync(It.Is<Settings>(s =>
            s.Theme == updateDto.Theme &&
            s.Language == updateDto.Language &&
            s.NotificationsEnabled == updateDto.NotificationsEnabled &&
            s.Currency == updateDto.Currency
        )), Times.Once);
    }

    [Fact]
    public async Task UpdateSettingsAsync_NoExistingSettings_CreatesNewSettingsWithUpdates()
    {
        // Arrange
        var userId = "user123";
        var updateDto = new UpdateSettingsDto
        {
            Theme = Theme.Dark,
            Language = "en-US",
            NotificationsEnabled = false,
            Currency = "USD"
        };

        _mockSettingsRepository.Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync((Settings?)null);

        var newSettings = new Settings
        {
            Id = "newsettings123",
            UserId = userId,
            Theme = updateDto.Theme,
            Language = updateDto.Language,
            NotificationsEnabled = updateDto.NotificationsEnabled,
            Currency = updateDto.Currency,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _mockSettingsRepository.Setup(x => x.CreateAsync(It.IsAny<Settings>()))
            .ReturnsAsync(newSettings);

        // Act
        var result = await _settingsService.UpdateSettingsAsync(userId, updateDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(updateDto.Theme.ToString(), result.Theme);
        Assert.Equal(updateDto.Language, result.Language);
        Assert.Equal(updateDto.NotificationsEnabled, result.NotificationsEnabled);
        Assert.Equal(updateDto.Currency, result.Currency);

        // Verify create was called instead of update
        _mockSettingsRepository.Verify(x => x.CreateAsync(It.Is<Settings>(s =>
            s.UserId == userId &&
            s.Theme == updateDto.Theme &&
            s.Language == updateDto.Language &&
            s.NotificationsEnabled == updateDto.NotificationsEnabled &&
            s.Currency == updateDto.Currency
        )), Times.Once);
        _mockSettingsRepository.Verify(x => x.UpdateAsync(It.IsAny<Settings>()), Times.Never);
    }

    [Theory]
    [InlineData(Theme.Light)]
    [InlineData(Theme.Dark)]
    public async Task UpdateSettingsAsync_DifferentThemes_UpdatesCorrectly(Theme theme)
    {
        // Arrange
        var userId = "user123";
        var updateDto = new UpdateSettingsDto { Theme = theme };
        var existingSettings = new Settings
        {
            Id = "settings123",
            UserId = userId,
            Theme = Theme.Light,
            Language = "pt-BR",
            NotificationsEnabled = true,
            Currency = "BRL"
        };

        _mockSettingsRepository.Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(existingSettings);
        _mockSettingsRepository.Setup(x => x.UpdateAsync(It.IsAny<Settings>()))
            .ReturnsAsync(existingSettings);

        // Act
        var result = await _settingsService.UpdateSettingsAsync(userId, updateDto);

        // Assert
        Assert.Equal(theme.ToString(), result.Theme);
    }

    [Theory]
    [InlineData("pt-BR")]
    [InlineData("en-US")]
    [InlineData("es-ES")]
    public async Task UpdateSettingsAsync_DifferentLanguages_UpdatesCorrectly(string language)
    {
        // Arrange
        var userId = "user123";
        var updateDto = new UpdateSettingsDto { Language = language };
        var existingSettings = new Settings
        {
            Id = "settings123",
            UserId = userId,
            Theme = Theme.Light,
            Language = "pt-BR",
            NotificationsEnabled = true,
            Currency = "BRL"
        };

        _mockSettingsRepository.Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(existingSettings);
        _mockSettingsRepository.Setup(x => x.UpdateAsync(It.IsAny<Settings>()))
            .ReturnsAsync(existingSettings);

        // Act
        var result = await _settingsService.UpdateSettingsAsync(userId, updateDto);

        // Assert
        Assert.Equal(language, result.Language);
    }
}