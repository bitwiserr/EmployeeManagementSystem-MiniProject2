using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using EMS.API.Services;
using EMS.API.Data;
using EMS.API.Models;
using EMS.API.DTOs;
using System;
using System.Threading.Tasks;

namespace EMS.Tests.Services;

[TestFixture]
public class EmployeeServiceTests
{
    private AppDbContext _context;
    private EmployeeService _service;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _service = new EmployeeService(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [Test]
    public async Task GetByIdAsync_ValidId_ReturnsEmployee()
    {
        // Arrange
        var employee = new Employee
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john@test.com",
            Phone = "1234567890",
            Department = "Engineering",
            Designation = "Developer",
            Salary = 75000,
            JoinDate = DateTime.UtcNow,
            Status = "Active"
        };
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByIdAsync(employee.Id);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.FirstName, Is.EqualTo("John"));
        Assert.That(result.LastName, Is.EqualTo("Doe"));
    }

    [Test]
    public async Task GetByIdAsync_InvalidId_ReturnsNull()
    {
        // Act
        var result = await _service.GetByIdAsync(999);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task CreateAsync_ValidEmployee_ReturnsCreatedEmployee()
    {
        // Arrange
        var request = new EmployeeRequestDto
        {
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane@test.com",
            Phone = "1234567890",
            Department = "Engineering",
            Designation = "Developer",
            Salary = 75000,
            JoinDate = DateTime.UtcNow,
            Status = "Active"
        };

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.FirstName, Is.EqualTo("Jane"));
        Assert.That(result.LastName, Is.EqualTo("Smith"));
        Assert.That(result.Email, Is.EqualTo("jane@test.com"));
        Assert.That(result.Id, Is.GreaterThan(0));
    }

    [Test]
    public async Task UpdateAsync_ValidId_ReturnsUpdatedEmployee()
    {
        // Arrange
        var employee = new Employee
        {
            FirstName = "Original",
            LastName = "Name",
            Email = "original@test.com",
            Phone = "1234567890",
            Department = "Engineering",
            Designation = "Developer",
            Salary = 50000,
            JoinDate = DateTime.UtcNow,
            Status = "Active"
        };
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        var updateRequest = new EmployeeRequestDto
        {
            FirstName = "Updated",
            LastName = "Name",
            Email = "updated@test.com",
            Phone = "9876543210",
            Department = "Marketing",
            Designation = "Manager",
            Salary = 80000,
            JoinDate = DateTime.UtcNow,
            Status = "Inactive"
        };

        // Act
        var result = await _service.UpdateAsync(employee.Id, updateRequest);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.FirstName, Is.EqualTo("Updated"));
        Assert.That(result.Department, Is.EqualTo("Marketing"));
        Assert.That(result.Salary, Is.EqualTo(80000));
    }

    [Test]
    public async Task UpdateAsync_InvalidId_ReturnsNull()
    {
        // Arrange
        var updateRequest = new EmployeeRequestDto
        {
            FirstName = "Updated",
            LastName = "Name",
            Email = "updated@test.com",
            Phone = "9876543210",
            Department = "Marketing",
            Designation = "Manager",
            Salary = 80000,
            JoinDate = DateTime.UtcNow,
            Status = "Active"
        };

        // Act
        var result = await _service.UpdateAsync(999, updateRequest);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task DeleteAsync_ValidId_ReturnsTrue()
    {
        // Arrange
        var employee = new Employee
        {
            FirstName = "Delete",
            LastName = "Me",
            Email = "delete@test.com",
            Phone = "1234567890",
            Department = "Engineering",
            Designation = "Developer",
            Salary = 75000,
            JoinDate = DateTime.UtcNow,
            Status = "Active"
        };
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.DeleteAsync(employee.Id);

        // Assert
        Assert.That(result, Is.True);

        // Verify employee is deleted
        var deleted = await _context.Employees.FindAsync(employee.Id);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeleteAsync_InvalidId_ReturnsFalse()
    {
        // Act
        var result = await _service.DeleteAsync(999);

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public async Task EmailExistsAsync_ExistingEmail_ReturnsTrue()
    {
        // Arrange
        var employee = new Employee
        {
            FirstName = "Test",
            LastName = "User",
            Email = "existing@test.com",
            Phone = "1234567890",
            Department = "Engineering",
            Designation = "Developer",
            Salary = 75000,
            JoinDate = DateTime.UtcNow,
            Status = "Active"
        };
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.EmailExistsAsync("existing@test.com");

        // Assert
        Assert.That(result, Is.True);
    }

    [Test]
    public async Task EmailExistsAsync_NewEmail_ReturnsFalse()
    {
        // Act
        var result = await _service.EmailExistsAsync("new@test.com");

        // Assert
        Assert.That(result, Is.False);
    }
}
