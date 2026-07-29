using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;
using CustomerCRUDproject.Data;
using CustomerCRUDproject.Models;
using CustomerCRUDproject.DTOs;
using Microsoft.EntityFrameworkCore.InMemory;
using Moq;

namespace CustomerCRUDproject.Tests.Services;

public class CustomerServiceTests
{
    

    private ApplicationDbContext GetDbContext()
    {

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }



    [Fact]
    public async Task GetAllCustomers_WhenActiveCustomersExist_ReturnsOnlyNonDeletedMappedDtos()
    {
        // Arrange
        using var context = GetDbContext();
        context.Customers.Add(new Customer { Id = 1, FullName = "Active User", IsDeleted = false });
        context.Customers.Add(new Customer { Id = 2, FullName = "Deleted User", IsDeleted = true });
        await context.SaveChangesAsync();

        var service = new CustomerService(context, NullLogger<CustomerService>.Instance);

        // Act
        var result = await service.GetAllCustomers();

        // Assert
        Assert.Single(result);
        Assert.Equal("Active User", result.First().Name);
    }

    [Fact]
    public async Task GetAllCustomers_WhenNoActiveCustomers_ReturnsEmptyList()
    {
        // Arrange
        using var context = GetDbContext();
        var service = new CustomerService(context, NullLogger<CustomerService>.Instance);

        // Act
        var result = await service.GetAllCustomers();

        // Assert
        Assert.Empty(result);
    }



    [Fact]
    public async Task GetCustomerById_WhenCustomerExistsAndIsActive_ReturnsMappedDto()
    {
        // Arrange
        using var context = GetDbContext();
        context.Customers.Add(new Customer { Id = 1, FullName = "Test User", Email = "test@test.com", IsDeleted = false });
        await context.SaveChangesAsync();

        var service = new CustomerService(context, NullLogger<CustomerService>.Instance);

        // Act
        var result = await service.GetCustomerById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test User", result.Name);
        Assert.Equal("test@test.com", result.Email);
    }

    [Fact]
    public async Task GetCustomerById_WhenCustomerIsSoftDeleted_ReturnsNull()
    {
        // Arrange
        using var context = GetDbContext();
        context.Customers.Add(new Customer { Id = 1, IsDeleted = true });
        await context.SaveChangesAsync();

        var service = new CustomerService(context, NullLogger<CustomerService>.Instance);

        // Act
        var result = await service.GetCustomerById(1);

        // Assert
        Assert.Null(result);
    }


    [Fact]
    public async Task CreateCustomer_WithValidDto_PersistsToDbAndReturnsMappedDto()
    {
        // Arrange
        using var context = GetDbContext();
        var service = new CustomerService(context, NullLogger<CustomerService>.Instance);
        var dto = new CustomerCreateUpdateDto
        {
            Name = "New User",
            Email = "new@test.com",
            PhoneNumber = "123456",
            Status = "Active"
        };

        // Act
        var result = await service.CreateCustomer(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New User", result.Name);

        // Assert
        var dbEntity = await context.Customers.SingleAsync();
        Assert.Equal("New User", dbEntity.FullName);
        Assert.Equal("Consumer", dbEntity.CustomerSegment);
        Assert.False(dbEntity.IsDeleted);
        Assert.NotEqual(default, dbEntity.CreatedAt);
    }


    [Fact]
    public async Task UpdateCustomer_WhenCustomerExistsAndActive_UpdatesAllFieldsAndReturnsDto()
    {
        // Arrange
        using var context = GetDbContext();
        context.Customers.Add(new Customer { Id = 1, FullName = "Old Name", IsDeleted = false });
        await context.SaveChangesAsync();

        var service = new CustomerService(context, NullLogger<CustomerService>.Instance);
        var dto = new CustomerCreateUpdateDto { Name = "Updated Name", Email = "up@test.com" };

        // Act
        var result = await service.UpdateCustomer(1, dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated Name", result.Name);

        var dbEntity = await context.Customers.FindAsync(1);
        Assert.Equal("Updated Name", dbEntity.FullName);
        Assert.NotNull(dbEntity.UpdatedAt);
    }



    [Fact]
    public async Task PatchCustomer_WithPartialFields_UpdatesOnlyProvidedFields()
    {
        // Arrange
        using var context = GetDbContext();
        context.Customers.Add(new Customer
        {
            Id = 1,
            FullName = "Original Name",
            Email = "keep@test.com",
            IsDeleted = false
        });
        await context.SaveChangesAsync();

        var service = new CustomerService(context, NullLogger<CustomerService>.Instance);

        var dto = new CustomerCreateUpdateDto { Name = "Patched Name", Status = "Inactive" };

        // Act
        var result = await service.PatchCustomer(1, dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Patched Name", result.Name);
        Assert.Equal("keep@test.com", result.Email); 

        var dbEntity = await context.Customers.FindAsync(1);
        Assert.Equal("Patched Name", dbEntity.FullName);
        Assert.Equal("keep@test.com", dbEntity.Email);
    }

    [Fact]
    public async Task DeleteCustomer_WhenActiveCustomerExists_SetsIsDeletedToTrueAndReturnsTrue()
    {
        // Arrange
        using var context = GetDbContext();
        context.Customers.Add(new Customer { Id = 1, FullName = "To Be Deleted", IsDeleted = false });
        await context.SaveChangesAsync();

        var service = new CustomerService(context, NullLogger<CustomerService>.Instance);

        // Act
        var result = await service.DeleteCustomer(1);

        // Assert
        Assert.True(result);

        var dbEntity = await context.Customers.IgnoreQueryFilters().SingleAsync(c => c.Id == 1);
        Assert.True(dbEntity.IsDeleted);
        Assert.NotNull(dbEntity.UpdatedAt);
    }

    [Fact]
    public async Task DeleteCustomer_WhenCustomerNotFound_ReturnsFalse()
    {
        // Arrange
        using var context = GetDbContext();
        var service = new CustomerService(context, NullLogger<CustomerService>.Instance);

        // Act
        var result = await service.DeleteCustomer(99);

        // Assert
        Assert.False(result);
    }
}