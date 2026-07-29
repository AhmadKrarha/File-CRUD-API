using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using CustomerCRUDproject.Data;
using CustomerCRUDproject.Models;

namespace CustomerCRUDproject.SeedData
{
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext context)
        {
            // Ensure the database schema is created
            context.Database.EnsureCreated();

            // 1. Seed Service Plans if empty
            if (!context.ServicePlans.Any())
            {
                var plans = new List<ServicePlan>
                {
                    new ServicePlan { PlanName = "Starter Prepaid", Price = 9.99m, DataQuotaGB = 10, VoiceMinutes = 500, SMSQuota = 100, BillingType = "Prepaid", CreatedAt = DateTime.UtcNow },
                    new ServicePlan { PlanName = "Super Unlimited", Price = 29.99m, DataQuotaGB = 100, VoiceMinutes = 5000, SMSQuota = 1000, BillingType = "Postpaid", CreatedAt = DateTime.UtcNow },
                    new ServicePlan { PlanName = "Data Only Pro", Price = 19.99m, DataQuotaGB = 50, VoiceMinutes = 0, SMSQuota = 0, BillingType = "Postpaid", CreatedAt = DateTime.UtcNow }
                };

                context.ServicePlans.AddRange(plans);
                context.SaveChanges();
            }

            // 2. Seed Customers if empty (loading from your existing customers.json)
            if (!context.Customers.Any())
            {
                var jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "customers.json");
                if (File.Exists(jsonPath))
                {
                    try
                    {
                        var jsonData = File.ReadAllText(jsonPath);
                        var jsonCustomers = JsonSerializer.Deserialize<List<JsonCustomer>>(jsonData);

                        if (jsonCustomers != null)
                        {
                            var customersToSeed = jsonCustomers.Select(jc => new Customer
                            {
                                FullName = jc.Name,
                                Email = jc.Email,
                                ContactNumber = jc.PhoneNumber,
                                Status = jc.IsActive ? "Active" : "Inactive",
                                CustomerSegment = "Consumer",
                                CreatedAt = DateTime.UtcNow,
                                IsDeleted = false
                            }).ToList();

                            context.Customers.AddRange(customersToSeed);
                            context.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to seed customers from JSON: {ex.Message}");
                    }
                }
            }

            // 3. Seed SIM Cards if empty
            if (!context.SimCards.Any())
            {
                var sims = new List<SimCard>
                {
                    new SimCard { ICCID = "89012345678901234561", IMSI = "234150987654321", SIMType = "Physical", CreatedAt = DateTime.UtcNow, IsDeleted = false },
                    new SimCard { ICCID = "89012345678901234562", IMSI = "234150987654322", SIMType = "eSIM", CreatedAt = DateTime.UtcNow, IsDeleted = false },
                    new SimCard { ICCID = "89012345678901234563", IMSI = "234150987654323", SIMType = "Physical", CreatedAt = DateTime.UtcNow, IsDeleted = false }
                };

                context.SimCards.AddRange(sims);
                context.SaveChanges();
            }
        }

        private class JsonCustomer
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string PhoneNumber { get; set; } = string.Empty;
            public bool IsActive { get; set; }
        }
    }
}
