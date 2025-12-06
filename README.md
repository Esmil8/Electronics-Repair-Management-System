# Electronics Repair Management System

**Project:** Electronics Repair Shop Management System  
**Technologies:** .NET 8, C#, Entity Framework Core, SQL Server, ASP.NET Web API  

---

## Description

Backend application to manage electronic device repairs.  
The system currently allows management of:

- Clients
- Technicians
- Devices 
- Repair Orders (CRUD, workflow, search, and pagination)

> Note: Currently, the system does not handle detailed diagnostics, spare parts, or a full service history with cost breakdown. These features will be added in future versions.

---

## Main Features

1. **Clients**: Create, update, delete, and list clients.  
2. **Technicians**: Create, update, delete, and list technicians.  
3. **Devices**: Manage devices to be repaired.  
4. **Repair Orders**:
   - Create, update, delete, and list orders.
   - Search orders by description, client, technician, or device.
   - Filter by status (`Pending`, `InProgress`, `Completed`, `Cancelled`) and dates.
   - Change order status following a defined workflow.

---

## Project Structure

- **TechRepairSystem.API** → Contains controllers and Web API configuration.  
- **TechRepairSystem.Application** → Contains services, DTOs, queries, and business logic.  
- **TechRepairSystem.Domain** → Main domain entities (Client, Technician, Device, Repair Order).  
- **TechRepairSystem.Infrastructure** → EF Core configuration, DbContext, and persistence.

---

## How to Run the Project

1. Open the solution in Visual Studio or VS Code.  
2. Configure the connection string in `appsettings.json` for SQL Server.  
3. Apply migrations:

```bash
dotnet ef database update --project TechRepairSystem.Infrastructure --startup-project TechRepairSystem.API
