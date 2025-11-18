using Microsoft.EntityFrameworkCore;
using PetCenter.Models;
using PetCenter.Models.Configuration;

namespace ProjetoDDD.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Pet> Pet { get; set; }
        public DbSet<User> User{ get; set; }
        public DbSet<Professional> Professional { get; set; }
        public DbSet<Schedule> Schedule { get; set; }


        public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
        {
            return await base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new ScheduleConfiguration());

        }
    }
}