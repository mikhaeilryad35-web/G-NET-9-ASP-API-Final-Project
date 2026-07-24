using E_commerce.Domain.common;
using E_commerce.Domain.Contracts;
using E_commerce.Domain.Entities.products;
using E_Commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.DataSeeding
{
    internal class CatalogDataSeeder(StoreDbContext dbContext , ILogger<CatalogDataSeeder> logger) : IDataSeeder
    {
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var PendingMigrations = await dbContext.Database.GetPendingMigrationsAsync(ct);
                if (PendingMigrations.Any())
                   await dbContext.Database.MigrateAsync(ct);

                var SeedRoot = Path.Combine(AppContext.BaseDirectory , "DataSeed");

               await SeedIfEmptyAsync<ProductBrand ,int>(SeedRoot, "brands", ct);
               await SeedIfEmptyAsync<ProductType, int>(SeedRoot, "types", ct);
               await SeedIfEmptyAsync<product, int>(SeedRoot, "products", ct);

               int result = await dbContext.SaveChangesAsync(ct);

                if (result > 0)
                    logger.LogInformation($"{result} Rows Added");
                else
                    logger.LogInformation("Databasw Already seeding ");

            }
            catch
            { 
            
            }
        }

        private async Task SeedIfEmptyAsync<T,TKey>(string rootPath ,string fileName ,CancellationToken ct) where T : BaseEntity<TKey>
        {
            if (await dbContext.Set<T>().AnyAsync()) 
            {
                logger.LogInformation("Table Already Has Data");
                return;
            }  

            var filePath = Path.Combine(rootPath, fileName);

            if (!File.Exists(filePath))
            {
                logger.LogWarning($"File{fileName} Is Not Exists");
                return; 
            }

            using var fileStreem = File.OpenRead(filePath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

            var items =  await JsonSerializer.DeserializeAsync<List<T>>(fileStreem , options , ct);
            if (items?.Any() ?? false)
                dbContext.Set<T>().AddRange(items);
        }
    }
}
