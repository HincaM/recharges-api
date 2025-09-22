using Microsoft.EntityFrameworkCore;
using recharges_api.Domain.Entities;
using System.Reflection;

namespace recharges_api.Infrastructure.Context
{
    public class ApplicationContext(DbContextOptions<ApplicationContext> options):  DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }
        public DbSet<Operator> Operators { get; set; }
        public DbSet<Recharge> Recharges { get; set; }
    }
}

