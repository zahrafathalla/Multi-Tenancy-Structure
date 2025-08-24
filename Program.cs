using Microsoft.EntityFrameworkCore;
using MultiTenancy.Middlewares;
using MultiTenancy.Repository;
using MultiTenancy.Repository.Context;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<ITenantDbContextFactory, TenantDbContextFactory>();
builder.Services.AddScoped<ITenantProvider, TenantProvider>();

builder.Services.AddScoped<TenantService>();

builder.Services.AddDbContext<MasterDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//builder.Services.AddDbContext<TenantDbContext>((sp, options) =>
//{
//    var tenantProvider = sp.GetRequiredService<ITenantProvider>();
//    var connectionString = tenantProvider.GetConnectionString();

//    options.UseSqlServer(connectionString);
//});


var app = builder.Build();



using var scope = app.Services.CreateScope();

var masterDb = scope.ServiceProvider.GetRequiredService<MasterDbContext>();
var tenants = masterDb.Tenants.ToList();

foreach (var tenant in tenants)
{
    var options = new DbContextOptionsBuilder<TenantDbContext>()
        .UseSqlServer(tenant.ConnectionString)
        .Options;

    using var tenantDb = new TenantDbContext(options);
    await tenantDb.Database.MigrateAsync();
}





// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.MapScalarApiReference();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.UseMiddleware<TenantMiddleware>();


app.Run();
