using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MultiTenancy.Core.RepositoryContracts;
using MultiTenancy.Core.ServiceContacts;
using MultiTenancy.Core.ServiceContracts;
using MultiTenancy.Repository.MasterRepository;
using MultiTenancy.Repository.TenantRepositories;
using MultiTenancy.Services.Helper;
using MultiTenancy.Services.ProductServices;
using MultiTenancy.Services.TenantServices;
using System.Text;

namespace MultiTenancy.Services
{
    public static class BusinessLayerService
    {
        public static void AddBusinessLayerService(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddScoped<ITenantService, TenantService>();
            services.AddScoped(typeof(IMasterGenericRepository<>), typeof(MasterGenericRepository<>));
            services.AddScoped(typeof(ITenantRepository<>), typeof(TenantRepository<>));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IProductService, ProductService>();


            services.AddOptions<JwtOptions>()
                    .BindConfiguration(JwtOptions.SectionName)
                    .ValidateDataAnnotations()
                    .ValidateOnStart();


            var jwtSettings = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>();

            services.AddAuthentication(opts =>
            {
                opts.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opts.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
              .AddJwtBearer(options =>
              {
                  options.SaveToken = true;
                  options.TokenValidationParameters = new TokenValidationParameters
                  {
                      ValidateIssuer = true,
                      ValidateAudience = true,
                      ValidateLifetime = true,
                      ValidateIssuerSigningKey = true,
                      ValidIssuer = jwtSettings?.Issuer,
                      ValidAudience = jwtSettings?.Audience,
                      IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings?.Key!)),
                      ClockSkew = TimeSpan.Zero
                  };
              });


        }


    }
}
