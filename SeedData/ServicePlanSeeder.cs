using CustomerCRUDproject.Data;
using Microsoft.EntityFrameworkCore;
using WcfService1;

namespace CustomerCRUDproject.SeedData
{
    public class ServicePlanSeeder
    {
        private readonly ApplicationDbContext _context;

        public ServicePlanSeeder(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            const int totalRecords = 1_000_000;
            const int batchSize = 10_000;


            for (int i = 0; i < totalRecords; i += batchSize)
            {
                var plans = FakeServicePlanGenerator.Generate(
                    batchSize,
                    i
                );

                await _context.ServicePlans.AddRangeAsync(plans);

                await _context.SaveChangesAsync();



                Console.WriteLine(
                    $"Inserted {i + batchSize:N0} Service Plans"
                );
            }
        }
    }
}