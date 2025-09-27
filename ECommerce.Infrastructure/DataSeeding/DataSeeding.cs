using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.DataSeeding
{
    public  class DataSeeding
    {
        public static void AddData(ECommerceContext dbContext)
        {

            if (dbContext.Brands.Count() == 0)
            {
                var brands = File.ReadAllText("../ECommerce.Infrastructure/DataJson/brands.json");
                var brandsresult = JsonSerializer.Deserialize<List<Brand>>(brands);
                if (brandsresult?.Count()>0)
                {
                    foreach (var item in brandsresult)
                    {
                        dbContext.Brands.Add(item);
                    }
                }
                


            }
            if (dbContext.Types.Count() == 0)
            {
                var types = File.ReadAllText("../ECommerce.Infrastructure/DataJson/types.json");
                var typesresult = JsonSerializer.Deserialize<List<Domain.Entities.Type>>(types);
                if (typesresult?.Count() > 0)
                {
                    foreach (var item in typesresult)
                    {
                        dbContext.Types.Add(item);
                    }
                }


            }

            if (dbContext.Products.Count() == 0)
            {

                var products = File.ReadAllText("../ECommerce.Infrastructure/DataJson/products.json");
                var productsresult = JsonSerializer.Deserialize<List<Product>>(products);
                if (productsresult?.Count() > 0)
                {
                    foreach (var item in productsresult)
                    {

                        dbContext.Products.Add(item);
                    }
                }
            }

            dbContext.SaveChanges();
        }
        
    }
}
