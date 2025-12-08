using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechRepairSystem.Domain.Entities;

namespace TechRepairSystem.Infrastructure.Configurations
{
    public class RepairOrderPartConfiguration : IEntityTypeConfiguration<RepairOrderPart>
    {
        public void Configure(EntityTypeBuilder<RepairOrderPart> builder)
        {
            builder.HasKey(rp => rp.Id);

            builder.Property(rp => rp.Quantity).IsRequired();

            builder.HasOne(rp => rp.RepairOrder)
                .WithMany(ro => ro.RepairOrderParts)
                .HasForeignKey(rp => rp.RepairOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(rp => rp.Part)
                .WithMany(p => p.RepairOrderParts)
                .HasForeignKey(rp => rp.PartId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
