using ECommerceAPI.Domain.Entities;
using ECommerceAPI.Infrastructure.Persistence.Data;
using ECommerceAPI.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ECommerceAPI.Infrastructure.Persistence
{
    
    public class DataSeeding(ECommerceDbContext _dbContext) : IDataSeeding
    {
       
        public async Task DataSeedAsync()
        {
            var pendingMigrations =await _dbContext.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
            {
               await _dbContext.Database.MigrateAsync();
            }
            if (!_dbContext.Products.Any())
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Infrastructure", "Persistence", "Data", "DataSeed", "products.json");
                Console.WriteLine($"Loading seed data from: {filePath}");

                var productsDataFromFile = File.OpenRead(filePath);
                var productsStoreInDatabase =await JsonSerializer.DeserializeAsync<List<Product>>(productsDataFromFile);

                if (productsStoreInDatabase!=null && productsStoreInDatabase.Any())
                {
                   await _dbContext.Products.AddRangeAsync(productsStoreInDatabase);
                }
            }
            await _dbContext.SaveChangesAsync();
        }
    }
}
