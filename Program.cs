using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MultiTenancy.Middlewares;
using MultiTenancy.Repository;
using MultiTenancy.Repository.Context;
using MultiTenancy.Services;
using MultiTenancy.Services.Helper;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<ITenantDbContextFactory, TenantDbContextFactory>();
builder.Services.AddScoped<ITenantProvider, TenantProvider>();

builder.Services.AddDbContext<MasterDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddScoped<TenantDbContext>(sp =>
{
    var tenantProvider = sp.GetRequiredService<ITenantProvider>();
    var connectionString = tenantProvider.GetConnectionString();

    var optionsBuilder = new DbContextOptionsBuilder<TenantDbContext>();
    optionsBuilder.UseSqlServer(connectionString);

    return new TenantDbContext(optionsBuilder.Options);
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

builder.Services.AddBusinessLayerService(builder.Configuration);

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

TokenGenerator.options = app.Services.GetService<IOptions<JwtOptions>>()!.Value;

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.UseMiddleware<TenantMiddleware>();


app.Run();
