using MaxiShop.Domain.Models;
using MaxiShop.Infrastructure.DbContexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxiShop.Infrastructure.Common
{
    public class SeedData
    {
        public static async Task SeedDataAsync(MaxiShopDBContext _dbcontext)
        {
            if (!_dbcontext.tblBrand.Any())
            {
                await _dbcontext.AddRangeAsync(
                    new Brand
                    {
                        Name = "Apple",
                        AddedOn = DateTime.UtcNow
                    },
                    new Brand
                    {
                        Name = "Samnsung",
                        AddedOn = DateTime.UtcNow
                    },
                    new Brand
                    {
                        Name = "Sony",
                        AddedOn = DateTime.UtcNow
                    },
                    new Brand
                    {
                        Name = "HP",
                        AddedOn = DateTime.UtcNow
                    });
                await _dbcontext.SaveChangesAsync();
            }
        }
    }
}
