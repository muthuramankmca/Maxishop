using MaxiShop.Domain.Contracts;
using MaxiShop.Domain.Models;
using MaxiShop.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxiShop.Infrastructure.Repositories
{
   
    public class BrandRepository : GenericRepository<Brand>, IBrandRepository
    {
        public BrandRepository(MaxiShopDBContext dBContext) : base(dBContext)
        {

        }
        public async Task UpdateAsync(Brand brand)
        {
            _dBContext.Update(brand);
            await _dBContext.SaveChangesAsync();
        }
    }
}
