using Microsoft.EntityFrameworkCore;
using DomainModel;
using Store.Api.Services;

namespace Store.Api
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddStoreApiServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Add DbContext with SQL Server
            services.AddDbContext<ReadingClubContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("ReadingClubDb"),
                    sqlServerOptions => sqlServerOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null)));

            // Add services
            services.AddScoped<IBookService, BookService>();

            return services;
        }
    }
}
