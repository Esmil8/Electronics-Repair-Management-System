
using TechRepairSystem.Domain.Entities;
using TechRepairSystem.Infrastructure.Persistence;


namespace TechRepairSystem.Infrastructure.Seeding
{
    public static class DataSeeder
    {
        public static void Seed(TechRepairSystemDbContext ctx)
        {

            if (ctx.Clients.Any() || ctx.Technicians.Any() || ctx.Devices.Any()) 
                return;


            var client1 = new Client { Name = "Esmil", Phone = "8091234567", Email = "esmil@example.com" };
            var client2 = new Client { Name = "Cliente Demo", Phone = "8097654321", Email = "demo@example.com" };
            ctx.Clients.AddRange(client1, client2);


            var tech1 = new Technician { Name = "Juan Perez", Phone = "8091112222", Specialty = "Moviles" };
            var tech2 = new Technician { Name = "María López", Phone = "8093334444", Specialty = "PC" };
            ctx.Technicians.AddRange(tech1, tech2);

            ctx.SaveChanges();


            var d1 = new Device { Brand = "Apple", Model = "iPhone X", SerialNumber = "SN1234", ClientId = client1.Id };
            var d2 = new Device { Brand = "Dell", Model = "Latitude 5490", SerialNumber = "SN5678", ClientId = client2.Id };
            ctx.Devices.AddRange(d1, d2);

            ctx.SaveChanges();
        }
    }
}
