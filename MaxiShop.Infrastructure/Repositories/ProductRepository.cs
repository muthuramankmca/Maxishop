using MaxiShop.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MaxiShop.Domain.Models;
using MaxiShop.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;
namespace MaxiShop.Infrastructure.Repositories
{
    public class ProductRepository :GenericRepository<Product>,IProductRepository
    {
        public ProductRepository(MaxiShopDBContext dBContext):base(dBContext)
        {

        }

    

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _dBContext.tblProduct.Include(x => x.Category).Include(x => x.Brand).AsNoTracking().ToListAsync();
        }
        public async Task<Product?> GetDetailsAsync(int id)
        {
            return await _dBContext.tblProduct
                .Include(x => x.Category)
                .Include(x => x.Brand)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }




  

        public async Task UpdateAsync(Product product)
        {
            _dBContext.Update(product);
            await _dBContext.SaveChangesAsync();
        }
    }
}
