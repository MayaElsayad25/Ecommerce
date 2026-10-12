using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.ProductModule;
using ECommerce.Persistences.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerce.Persistences.Data.DataSeed
{
    public class DataIntializer : IDataIntializer
    {
        private readonly StoreDbContext _dbContext;
        public DataIntializer(StoreDbContext dbContext)
        {
            _dbContext = dbContext;

        }
        public void Intialize()
        {
            try
            {
                var HasProducts = _dbContext.Products.Any();
                var HasBrands = _dbContext.ProductBrands.Any();
                var HasTypes  = _dbContext.ProductTypes.Any();

                if (!HasBrands)
                {
                    SeedDataFronJson<ProductBrand, int>("brands.json", _dbContext.ProductBrands);
                }
                if (!HasTypes)
                {
                    SeedDataFronJson<ProductType, int>("types.json", _dbContext.ProductTypes);
                }
                _dbContext.SaveChanges();
                if (!HasProducts)
                {
                    SeedDataFronJson<Product, int>("products.json", _dbContext.Products);
                }
                _dbContext.SaveChanges();


            }
            catch (Exception ex)
            {
                Console.WriteLine($"data seed failed : {ex}");
            }



           
        }
        private void SeedDataFronJson<T, TKey>(string FileName, DbSet<T> dbset) where T : BaseEntity<TKey>
        {
            //C:\API\Ecommerce\ECommerce.Persistences\Data\DataSeed\JSONfile\brands.json
            var FilePath = @"..\ECommerce.Persistences\Data\DataSeed\JSONfile\" + FileName;
            if (!File.Exists(FilePath))
            {
                Console.WriteLine($"File Not Found: {FilePath}");
                return;
            }

            Console.WriteLine($"File Found: {FilePath}");
            try
            {
                using var datastreams = File.OpenRead(FilePath);
                var data = JsonSerializer.Deserialize<List<T>>(datastreams, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (data is not null)
                    dbset.AddRange(data);

            }
            catch (Exception ex )
            {
             Console.WriteLine($"Error While Reading Json File :{ex}");
            }
        }
    }
}
