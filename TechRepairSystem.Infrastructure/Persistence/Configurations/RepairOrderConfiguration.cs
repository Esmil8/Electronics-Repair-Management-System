using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechRepairSystem.Domain.Entities;

namespace TechRepairSystem.Infrastructure.Configurations
{
    public class RepairOrderConfiguration : IEntityTypeConfiguration<RepairOrder>
    {
        public void Configure(EntityTypeBuilder<RepairOrder> builder)
        {
            builder.HasKey(ro => ro.Id);

            builder.Property(ro => ro.Description)
                .IsRequired();

            builder.Property(ro => ro.EstimatedCost)
                .HasColumnType("decimal(18,2)");

            builder.Property(ro => ro.Status)
                .IsRequired();

            builder.Property(ro => ro.CreatedAt)
                .IsRequired();


            // 🔥 IMPORTANTÍSIMO: NO ACTION EN TODAS LAS RELACIONES
            builder.HasOne(ro => ro.Client)
                .WithMany(c => c.RepairOrders)
                .HasForeignKey(ro => ro.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ro => ro.Device)
                .WithMany(d => d.RepairOrders)
                .HasForeignKey(ro => ro.DeviceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ro => ro.Technician)
                .WithMany(t => t.RepairOrders)
                .HasForeignKey(ro => ro.TechnicianId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
