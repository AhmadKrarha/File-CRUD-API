using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Xunit;
using CustomerCRUDproject.Data;
using CustomerCRUDproject.Models;
using CustomerCRUDproject.DTOs;
using CustomerCRUDproject.Services;

namespace CustomerCRUDproject.Tests.Services
{
    public class ServicePlanServiceTests
    {
        private ApplicationDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        private IDistributedCache GetCache()
        {
            var options = Options.Create(new MemoryDistributedCacheOptions());
            return new MemoryDistributedCache(options);
        }

        [Fact]
        public async Task GetAllPlansAsync_WhenCacheIsPopulated_ReturnsFromCacheWithoutHittingDb()
        {
            // Arrange
            using var context = GetDbContext();
            var cache = GetCache();
            var service = new ServicePlanService(context, cache);

            var cachedDtos = new List<ServicePlanDto>
            {
                new ServicePlanDto { Id = 1, Name = "Basic Plan (From Cache)" },
                new ServicePlanDto { Id = 2, Name = "Pro Plan (From Cache)" }
            };
            var serialized = JsonSerializer.Serialize(cachedDtos);
            await cache.SetStringAsync("all_service_plans", serialized);

            // Act
            var result = await service.GetAllPlansAsync();

            // Assert
            Assert.NotEmpty(result);
            Assert.Equal(2, result.Count());
            Assert.Equal("Basic Plan (From Cache)", result.First().Name);
        }

        [Fact]
        public async Task GetAllPlansAsync_WhenCacheIsEmpty_FetchesFromDbAndSavesToCache()
        {
            // Arrange
            using var context = GetDbContext();
            var cache = GetCache();
            var service = new ServicePlanService(context, cache);

            context.ServicePlans.Add(new ServicePlan { Id = 1, PlanName = "Enterprise Plan", IsDeleted = false });
            await context.SaveChangesAsync();

            var cacheBefore = await cache.GetStringAsync("all_service_plans");
            Assert.Null(cacheBefore);

            // Act
            var result = await service.GetAllPlansAsync();

            // Assert
            Assert.Single(result);
            Assert.Equal("Enterprise Plan", result.First().Name);

            var cacheAfter = await cache.GetStringAsync("all_service_plans");
            Assert.NotNull(cacheAfter); // 
            
            var cachedPlans = JsonSerializer.Deserialize<IEnumerable<ServicePlanDto>>(cacheAfter);
            Assert.Single(cachedPlans);
            Assert.Equal("Enterprise Plan", cachedPlans.First().Name);
        }

        [Fact]
        public async Task GetPlanByIdAsync_WhenPlanExistsAndActive_ReturnsMappedDto()
        {
            // Arrange
            using var context = GetDbContext();
            var cache = GetCache();
            var service = new ServicePlanService(context, cache);

            context.ServicePlans.Add(new ServicePlan { Id = 5, PlanName = "Gold Plan", IsDeleted = false });
            await context.SaveChangesAsync();

            // Act
            var result = await service.GetPlanByIdAsync(5);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Gold Plan", result.Name);
        }

        [Fact]
        public async Task GetPlanByIdAsync_WhenPlanIsSoftDeleted_ReturnsNull()
        {
            // Arrange
            using var context = GetDbContext();
            var cache = GetCache();
            var service = new ServicePlanService(context, cache);

            context.ServicePlans.Add(new ServicePlan { Id = 5, PlanName = "Deleted Plan", IsDeleted = true });
            await context.SaveChangesAsync();

            // Act
            var result = await service.GetPlanByIdAsync(5);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetPlanByIdAsync_WhenPlanDoesNotExist_ReturnsNull()
        {
            // Arrange
            using var context = GetDbContext();
            var cache = GetCache();
            var service = new ServicePlanService(context, cache);

            // Act
            var result = await service.GetPlanByIdAsync(999);

            // Assert
            Assert.Null(result);
        }
    }
}
