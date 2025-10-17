using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using TestCase.Server.Data.Models;

namespace TestCase.Server.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Station> Stations => Set<Station>();
        public DbSet<Journey> Journeys => Set<Journey>();
        public DbSet<SeatCell> SeatCells => Set<SeatCell>();
        public DbSet<Ticket> Tickets => Set<Ticket>();

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Journey>()
                .HasOne(j => j.FromStation)
                .WithMany()
                .HasForeignKey(j => j.From)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Journey>()
                .HasOne(j => j.ToStation)
                .WithMany()
                .HasForeignKey(j => j.To)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
