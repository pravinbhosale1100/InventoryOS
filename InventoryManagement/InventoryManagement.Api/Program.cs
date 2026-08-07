using InventoryOS.Application.Common;
using InventoryOS.Application.Inventory.Command.StockIn;
using InventoryOS.Application.Inventory.Interfaces;
using InventoryOS.Application.Products.Interfaces;
using InventoryOS.Application.Suppliers.Interfaces;
using InventoryOS.Infrastructure;
using InventoryOS.Infrastructure.Persistence;
using InventoryOS.Infrastructure.Persistence.Repositories;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Ensure the AddInfrastructure extension method is implemented and accessible
// If the method is missing, you need to implement it in the appropriate namespace and assembly
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<IProductRepository,ProductRepository>();
builder.Services.AddScoped<ISupplierRepository,SupplierRepository>();
builder.Services.AddScoped<IInventoryTransactionRepository, InventoryTransactionRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<StockInCommandHandler>();
builder.Services.AddScoped<DatabaseSeeder>();

var app = builder.Build();
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider
        .GetRequiredService<DatabaseSeeder>();

    await seeder.SeedAsync();
}
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
