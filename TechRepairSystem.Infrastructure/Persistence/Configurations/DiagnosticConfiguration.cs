using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechRepairSystem.Domain.Entities;

namespace TechRepairSystem.Infrastructure.Configurations
{
    public class DiagnosticConfiguration : IEntityTypeConfiguration<Diagnostic>
    {
        public void Configure(EntityTypeBuilder<Diagnostic> builder)
        {
            builder.HasKey(d => d.Id);

            builder.Property(d => d.Description)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(d => d.CreatedAt)
                .IsRequired();

            builder.HasOne(d => d.RepairOrder)
                .WithMany(ro => ro.Diagnostics)
                .HasForeignKey(d => d.RepairOrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
