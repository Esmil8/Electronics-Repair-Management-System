using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechRepairSystem.Domain.Entities;

namespace TechRepairSystem.Infrastructure.Configurations
{
    public class ServiceHistoryConfiguration : IEntityTypeConfiguration<ServiceHistory>
    {
        public void Configure(EntityTypeBuilder<ServiceHistory> builder)
        {
            builder.HasKey(sh => sh.Id);

            builder.Property(sh => sh.Action)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(sh => sh.CreatedAt).IsRequired();

            builder.HasOne(sh => sh.RepairOrder)
                .WithMany(ro => ro.ServiceHistories)
                .HasForeignKey(sh => sh.RepairOrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
