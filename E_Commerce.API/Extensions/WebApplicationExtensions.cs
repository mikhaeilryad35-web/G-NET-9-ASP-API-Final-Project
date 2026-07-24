using E_commerce.Domain.Contracts;
using Microsoft.AspNetCore.Builder;

namespace E_Commerce.API.Extensions
{
    public static class WebApplicationExtensions
    {
        public static async Task<WebApplication> SeedAndMigrateDataAysnc(this WebApplication app)
        {
            using var Scope = app.Services.CreateScope();
            var seeder = Scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Catalog");

            await seeder.SeedDataAsync();
            return app;
        }
    }
}
