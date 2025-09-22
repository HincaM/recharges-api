using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using recharges_api.Domain.Entities;

namespace recharges_api.Infrastructure.Configurations
{
    public class RechargeConfiguration : IEntityTypeConfiguration<Recharge>
    {
        public void Configure(EntityTypeBuilder<Recharge> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(p => p.OperatorId).IsRequired();
            builder.Property(p => p.Amount).IsRequired();
            builder.Property(p => p.CreateAt).IsRequired();

            builder.HasOne(m => m.Operator).WithMany(m => m.Recharges).HasForeignKey(fk => fk.OperatorId);
        }
    }
}
