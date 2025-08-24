
using FacilityLeasing;
using FacilityLeasing.Data;
using FacilityLeasing.Data.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var configuration = builder.Configuration;
var databaseConnectionString = configuration.GetConnectionString("DbConnection");
builder.Services.AddApplicationDbContext(databaseConnectionString!);

builder.Services.AddAuthenticationConfigurations();

var mapperLicenceKey = configuration.GetSection("AutoMapperLicenceKey").Value!;
builder.Services.AddMappers(mapperLicenceKey);

builder.Services.AddRepositories();
builder.Services.AddApplicationServices();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddApplicationSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthentication();  
app.UseAuthorization();


app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BaseContext>();
    var seeder = new DataSeeder(context);
    await seeder.ExecuteAsync();
}

app.Run();

