using Microsoft.EntityFrameworkCore;
using SDGESGPlatform.API.Models;
using System;
using System.Linq;

namespace SDGESGPlatform.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Investment> Investments { get; set; }
        public DbSet<RefundRequest> RefundRequests { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ✅ Project → Manager (User)
            modelBuilder.Entity<Project>()
                .HasOne(p => p.Manager)
                .WithMany()
                .HasForeignKey(p => p.ManagerId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete

            // ✅ Complex type
            modelBuilder.Entity<Project>().OwnsOne(p => p.ESGScore);

            // ✅ List<int> → string
            modelBuilder.Entity<Project>()
                .Property(p => p.TargetedSDGs)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.None).Select(int.Parse).ToList()
                );

            // ✅ List<string> → string
            modelBuilder.Entity<Project>()
                .Property(p => p.ESGCategoryMapping)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.None).ToList()
                );

            modelBuilder.Entity<Project>()
                .Property(p => p.Documents)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.None).ToList()
                );

            modelBuilder.Entity<Project>()
                .Property(p => p.TeamMembers)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.None).ToList()
                );

            // ✅ Dictionary<int, int> → string
            modelBuilder.Entity<Project>()
                .Property(p => p.SDGProgressPerGoal)
                .HasConversion(
                    v => string.Join(';', v.Select(kvp => $"{kvp.Key}:{kvp.Value}")),
                    v => v.Split(';', StringSplitOptions.None)
                          .Select(s => s.Split(':', StringSplitOptions.None))
                          .ToDictionary(kvp => int.Parse(kvp[0]), kvp => int.Parse(kvp[1]))
                );

            // ✅ Dictionary<int, double> → string
            modelBuilder.Entity<Project>()
                .Property(p => p.RelevanceWeightingPerSDG)
                .HasConversion(
                    v => string.Join(';', v.Select(kvp => $"{kvp.Key}:{kvp.Value}")),
                    v => v.Split(';', StringSplitOptions.None)
                          .Select(s => s.Split(':', StringSplitOptions.None))
                          .ToDictionary(kvp => int.Parse(kvp[0]), kvp => double.Parse(kvp[1]))
                );

            // ✅ RefundRequest → Investment (Cascade)
            modelBuilder.Entity<RefundRequest>()
                .HasOne(r => r.Investment)
                .WithMany()
                .HasForeignKey(r => r.InvestmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // ✅ RefundRequest → User (Restrict)
            modelBuilder.Entity<RefundRequest>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
