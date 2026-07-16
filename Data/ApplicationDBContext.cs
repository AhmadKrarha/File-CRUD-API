using Microsoft.EntityFrameworkCore;
using CustomerCRUDproject.Models;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CustomerCRUDproject.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; } 
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<ServicePlan> ServicePlans { get; set; }
        public DbSet<SimCard> SimCards { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<SimCard>()
                .HasIndex(s => s.SubscriptionId)
                .IsUnique()
                .HasFilter("[SubscriptionId] IS NOT NULL"); 

            modelBuilder.Entity<Subscription>()
                .HasOne(s => s.SimCard)
                .WithOne(sc => sc.Subscription)
                .HasForeignKey<SimCard>(sc => sc.SubscriptionId);

            modelBuilder.Entity<SimCard>() .HasIndex(s => s.ICCID).IsUnique();

            modelBuilder.Entity<SimCard>()
                .HasIndex(s => s.IMSI)
                .IsUnique();

            modelBuilder.Entity<Subscription>()
                .HasIndex(s => s.MSISDN)
                .IsUnique();
        }

    }
}