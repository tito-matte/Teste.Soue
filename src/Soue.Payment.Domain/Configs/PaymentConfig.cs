using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Soue.Payment.Domain.Models;

namespace Soue.Payment.Domain.Configs
{
    public sealed class PaymentConfig : IEntityTypeConfiguration<PaymentModel>
    {
        public void Configure(EntityTypeBuilder<PaymentModel> builder)
        {
            builder.ToTable("Payment");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Property(s => s.ExternalId).IsRequired();
            builder.Property(s => s.Status).IsRequired();
            builder.Property(s => s.Provider).IsRequired();
            builder.Property(s => s.GrossAmount).IsRequired().HasPrecision(18, 2);
            builder.Property(s => s.Fee).IsRequired().HasPrecision(7, 2);
            builder.Ignore(s => s.NetAmount);
        }
    }
}