using SKYNETCORE.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SKYNET_INFRASTRUCTURE.Data;

public class StoreContextSeed
{
    public static async Task SeedAsync(StoreContext context)
    {
        var seedDataDirectory = Path.Combine(AppContext.BaseDirectory, "Data", "SeedData");
        
        if (!context.Products.Any())
        {
            var productsData = await File.ReadAllTextAsync(Path.Combine(seedDataDirectory, "products.json"));

            var products = JsonSerializer.Deserialize<List<Product>>(productsData);

            if (products == null)
            {
                return;

            }

            context.Products.AddRange(products);

            await context.SaveChangesAsync();
        }

        if (!context.DeliveryMethods.Any())
        {
            var deliveryData = await File.ReadAllTextAsync(Path.Combine(seedDataDirectory, "delivery.json"));

            var methods = JsonSerializer.Deserialize<List<DeliveryMethod>>(deliveryData);

            if (methods == null)
            {
                return;

            }

            context.DeliveryMethods.AddRange(methods);

            await context.SaveChangesAsync();
        }
    }
}
