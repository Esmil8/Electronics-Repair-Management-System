using Microsoft.EntityFrameworkCore;
using TechRepairSystem.Application.Clients.Interfaces;
using TechRepairSystem.Application.Clients;
using TechRepairSystem.Infrastructure.Persistence;
using TechRepairSystem.Application.RepairOrders;
using TechRepairSystem.Application.Technicians; 
using TechRepairSystem.Application.Devices; 
using FluentValidation;
using FluentValidation.AspNetCore;
using TechRepairSystem.Infrastructure.Seeding;
using TechRepairSystem.Application.Clients.Validators;
using TechRepairSystem.Application.Parts;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<TechRepairSystemDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IRepairOrderService, RepairOrderService>();
builder.Services.AddScoped<ITechnicianService, TechnicianService>();
builder.Services.AddScoped<IDeviceService, DeviceService>();
builder.Services.AddScoped<PartService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();



builder.Services.AddValidatorsFromAssemblyContaining<ClientCreateDtoValidator>();
builder.Services.AddFluentValidationClientsideAdapters();



builder.Services.AddFluentValidationAutoValidation();


builder.Services.AddFluentValidationClientsideAdapters();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


if (app.Environment.IsDevelopment())
{


    using (var scope = app.Services.CreateScope())
    {
        var ctx = scope.ServiceProvider.GetRequiredService<TechRepairSystemDbContext>();
        DataSeeder.Seed(ctx);
    }

    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseMiddleware<TechRepairSystem.API.Middleware.ExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
