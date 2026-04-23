using Moq;
using NUnit.Framework;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using EMS.API.Services;
using EMS.API.Data;
using EMS.API.DTOs;
using EMS.API.Models;
using System.Threading.Tasks;

namespace EMS.Tests.Services;

[TestFixture]
public class AuthServiceTests
{
    private AppDbContext _context;
    private AuthService _service;
    private Mock<IConfiguration> _mockConfig;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);

        _mockConfig = new Mock<IConfiguration>();
        _mockConfig.Setup(c => c["Jwt:Key"]).Returns("TestSecretKeyForUnitTests1234567890123456");
        _mockConfig.Setup(c => c["Jwt:Issuer"]).Returns("TestIssuer");
        _mockConfig.Setup(c => c["Jwt:Audience"]).Returns("TestAudience");
        _mockConfig.Setup(c => c["Jwt:ExpiryHours"]).Returns("8");

        _service = new AuthService(_context, _mockConfig.Object);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [Test]
    public async Task RegisterAsync_NewUser_ReturnsSuccess()
    {
        // Arrange
        var request = new RegisterRequestDto
        {
            Username = "newuser",
            Password = "password123",
            Role = "Viewer"
        };

        // Act
        var result = await _service.RegisterAsync(request);

        // Assert
        Assert.That(result.Success, Is.True);
        Assert.That(result.Message, Is.EqualTo("Registration successful"));
    }

    [Test]
    public async Task RegisterAsync_DuplicateUser_ReturnsFailure()
    {
        // Arrange
        var request = new RegisterRequestDto
        {
            Username = "duplicateuser",
            Password = "password123",
            Role = "Viewer"
        };
        await _service.RegisterAsync(request);

        // Act
        var result = await _service.RegisterAsync(request);

        // Assert
        Assert.That(result.Success, Is.False);
        Assert.That(result.Message, Is.EqualTo("Username already exists"));
    }

    [Test]
    public async Task LoginAsync_ValidCredentials_ReturnsSuccess()
    {
        // Arrange
        var registerRequest = new RegisterRequestDto
        {
            Username = "loginuser",
            Password = "password123",
            Role = "Admin"
        };
        await _service.RegisterAsync(registerRequest);

        // Act
        var loginRequest = new LoginRequestDto
        {
            Username = "loginuser",
            Password = "password123"
        };
        var result = await _service.LoginAsync(loginRequest);

        // Assert
        Assert.That(result.Success, Is.True);
        Assert.That(result.Username, Is.EqualTo("loginuser"));
        Assert.That(result.Token, Is.Not.Null.And.Not.Empty);
    }

    [Test]
    public async Task LoginAsync_InvalidPassword_ReturnsFailure()
    {
        // Arrange
        var registerRequest = new RegisterRequestDto
        {
            Username = "testuser",
            Password = "correct123",
            Role = "Viewer"
        };
        await _service.RegisterAsync(registerRequest);

        // Act
        var loginRequest = new LoginRequestDto
        {
            Username = "testuser",
            Password = "wrongpassword"
        };
        var result = await _service.LoginAsync(loginRequest);

        // Assert
        Assert.That(result.Success, Is.False);
        Assert.That(result.Message, Is.EqualTo("Invalid username or password"));
    }

    [Test]
    public async Task LoginAsync_NonExistentUser_ReturnsFailure()
    {
        // Act
        var loginRequest = new LoginRequestDto
        {
            Username = "nonexistent",
            Password = "password123"
        };
        var result = await _service.LoginAsync(loginRequest);

        // Assert
        Assert.That(result.Success, Is.False);
        Assert.That(result.Message, Is.EqualTo("Invalid username or password"));
    }
}