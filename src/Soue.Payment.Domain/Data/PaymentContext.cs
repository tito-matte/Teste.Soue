using Microsoft.EntityFrameworkCore;
using Soue.Payment.Domain.Configs;
using Soue.Payment.Domain.Models;

namespace Soue.Payment.Domain.Data
{
    public sealed class PaymentContext(DbContextOptions<PaymentContext> options) : DbContext(options)
    {
        public DbSet<PaymentModel> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new PaymentConfig());
            base.OnModelCreating(modelBuilder);
        }
    }
}