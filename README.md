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
- Diagnostics (add and list diagnostics per repair order)
- Spare Parts (add parts to repair orders with automatic quantity updates)
- Service History (automatic logging of changes and actions)

> Note: The system now keeps a complete service history automatically, recording events like creating orders, adding diagnostics, adding parts, and changing order status.

---

## Main Features

1. **Clients**: Create, update, delete, and list clients.  
2. **Technicians**: Create, update, delete, and list technicians.  
3. **Devices**: Manage devices to be repaired.  
4. **Repair Orders**:
   - Create, update, delete, and list orders.
   - Search orders by description, client, technician, or device.
   - Filter by status (`Pending`, `InProgress`, `Completed`, `Cancelled`) and dates.
   - Change order status following a defined workflow (status transitions are validated).
   - Automatic service history logging for:
     - Order creation
     - Status changes
     - Adding diagnostics
     - Adding parts (quantities summed if the part already exists)
5. **Diagnostics**:  
   - Add diagnostics to repair orders.  
   - List all diagnostics per order.  
   - Each diagnostic addition is logged in service history.
6. **Spare Parts**:
   - Add parts to repair orders.
   - Automatic quantity accumulation if the part already exists.
   - Each addition is logged in service history.
7. **Service History**:
   - Automatic logging of all relevant actions.
   - List complete service history per repair order.
   - Includes timestamps and details of actions.



**Human Registration**
- I have added a repair order for name of the device, Technician and client 8/12/2025
- Get all the information about the repair order just with the name of the people or device

## Project Structure

- **TechRepairSystem.API** → Contains controllers and Web API configuration.  
- **TechRepairSystem.Application** → Contains services, DTOs, queries, business logic, and automatic service history handling.  
- **TechRepairSystem.Domain** → Main domain entities (Client, Technician, Device, Repair Order, Diagnostic, RepairOrderPart, ServiceHistory).  
- **TechRepairSystem.Infrastructure** → EF Core configuration, DbContext, and persistence.

---

## How to Run the Project

1. Open the solution in Visual Studio or VS Code.  
2. Configure the connection string in `appsettings.json` for SQL Server.  
3. Apply migrations:

```bash
dotnet ef database update --project TechRepairSystem.Infrastructure --startup-project TechRepairSystem.API
