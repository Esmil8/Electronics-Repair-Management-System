using Microsoft.EntityFrameworkCore;
using TechRepairSystem.Domain.Entities;
using TechRepairSystem.Infrastructure.Configurations;

namespace TechRepairSystem.Infrastructure.Persistence
{
    public class TechRepairSystemDbContext : DbContext
    {
        public TechRepairSystemDbContext(DbContextOptions<TechRepairSystemDbContext> options)
            : base(options)
        {
        }
        

        
        public DbSet<Client> Clients { get; set; }
        public DbSet<Technician> Technicians { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<Repair> Repairs { get; set; }
        public DbSet<Part> Parts { get; set; }
        public DbSet<RepairPart> RepairParts { get; set; }
        public DbSet<RepairOrder> RepairOrders { get; set; }
        public DbSet<Diagnostic> Diagnostics { get; set; }
        public DbSet<RepairOrderPart> RepairOrderParts { get; set; }
        public DbSet<ServiceHistory> ServiceHistories { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new RepairOrderConfiguration());
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TechRepairSystemDbContext).Assembly);


            modelBuilder.Entity<RepairPart>()
                .HasKey(rp => new { rp.RepairId, rp.PartId });

            modelBuilder.Entity<RepairPart>()
                .HasOne(rp => rp.Repair)
                .WithMany(r => r.RepairParts)
                .HasForeignKey(rp => rp.RepairId);

            modelBuilder.Entity<RepairPart>()
                .HasOne(rp => rp.Part)
                .WithMany(p => p.RepairParts)
                .HasForeignKey(rp => rp.PartId);


            modelBuilder.Entity<RepairOrderPart>()
                .HasKey(rp => rp.Id);

            modelBuilder.Entity<RepairOrderPart>()
                .HasOne(rp => rp.RepairOrder)
                .WithMany(ro => ro.RepairOrderParts)
                .HasForeignKey(rp => rp.RepairOrderId);

            modelBuilder.Entity<RepairOrderPart>()
                .HasOne(rp => rp.Part)
                .WithMany(p => p.RepairOrderParts)
                .HasForeignKey(rp => rp.PartId);



            modelBuilder.Entity<Device>()
                .HasOne(d => d.Client)
                .WithMany(c => c.Devices)
                .HasForeignKey(d => d.ClientId);


            modelBuilder.Entity<Repair>()
                .HasOne(r => r.Technician)
                .WithMany(t => t.Repairs)
                .HasForeignKey(r => r.TechnicianId);


            modelBuilder.Entity<Repair>()
                .HasOne(r => r.Device)
                .WithMany(d => d.Repairs)
                .HasForeignKey(r => r.DeviceId);


        modelBuilder.Entity<Part>()
            .Property(p => p.Price)
            .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Repair>()
            .Property(r => r.Cost)
            .HasColumnType("decimal(18,2)");


            modelBuilder.Entity<RepairOrder>()
        .HasOne(ro => ro.Client)
        .WithMany(c => c.RepairOrders)
        .HasForeignKey(ro => ro.ClientId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<RepairOrder>()
        .HasOne(ro => ro.Device)
        .WithMany(d => d.RepairOrders)
        .HasForeignKey(ro => ro.DeviceId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<RepairOrder>()
        .HasOne(ro => ro.Technician)
        .WithMany(t => t.RepairOrders)
        .HasForeignKey(ro => ro.TechnicianId)
        .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ServiceHistory>(e =>
        {
            e.Property(x => x.Action).HasMaxLength(500);
        });

        
        }
    }
}
