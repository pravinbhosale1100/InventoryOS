using InventoryOS.Infrastructure;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Ensure the AddInfrastructure extension method is implemented and accessible
// If the method is missing, you need to implement it in the appropriate namespace and assembly
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
