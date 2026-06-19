using Microsoft.EntityFrameworkCore;
using Store.Api.Data;
using Store.Api.Services;

namespace Store.Api
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddStoreApiServices(this IServiceCollection services)
        {
            // Add DbContext with In-Memory database
            services.AddDbContext<StoreDbContext>(options =>
                options.UseInMemoryDatabase("StoreDb"));

            // Add services
            services.AddScoped<IBookService, BookService>();

            return services;
        }
    }
}
