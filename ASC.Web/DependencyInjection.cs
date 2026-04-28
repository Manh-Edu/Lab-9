using ASC.Business;
using ASC.Business.Interfaces;
using ASC.Web.Data;
using ASC.Web.Services;
using Microsoft.Extensions.Configuration;

namespace ASC.Web
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddMyDependencyGroup(this IServiceCollection services, IConfiguration configuration)
        {
            // Add memory cache
            services.AddMemoryCache();

            // Add session
            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Add navigation cache operations
            services.AddSingleton<INavigationCacheOperations, NavigationCacheOperations>();

            services.AddAuthentication().AddGoogle(options =>
            {
                IConfigurationSection googleAuthNSection = configuration.GetSection("Google:Identity");
                options.ClientId = googleAuthNSection["ClientId"]!;
                options.ClientSecret = googleAuthNSection["ClientSecret"]!;

                options.CorrelationCookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Lax;
            });

            // Distributed Redis cache for Master Data
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = configuration["Redis:ConnectionString"];
                options.InstanceName = configuration["Redis:InstanceName"];
            });

            // Add MasterDataOperations
            services.AddScoped<IMasterDataOperations, MasterDataOperations>();
            services.AddScoped<IMasterDataCacheOperations, MasterDataCacheOperations>();
            services.AddScoped<IServiceRequestOperations, ServiceRequestOperations>();
            services.AddAutoMapper(typeof(ApplicationDbContext));

            return services;
        }
    }
}
