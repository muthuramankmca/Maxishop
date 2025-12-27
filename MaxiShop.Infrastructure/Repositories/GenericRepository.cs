using MaxiShop.Domain.Common;
using MaxiShop.Domain.Contracts;
using MaxiShop.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MaxiShop.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseModel
    {
        protected readonly MaxiShopDBContext _dBContext;

        public GenericRepository(MaxiShopDBContext dBContext)
        {
            _dBContext = dBContext;
        }

        public async Task<T> CreateAsync(T Entity)
        {
            var Addedentity = await _dBContext.Set<T>().AddAsync(Entity);
            await _dBContext.SaveChangesAsync();
            return Addedentity.Entity;
        }

        public async Task DeleteAsync(T Entity)
        {

            _dBContext.Remove(Entity);
            await _dBContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dBContext.Set<T>().AsNoTracking().ToListAsync();
        }

        public async Task<T> GetBYIdAsync(Expression<Func<T, bool>> Condition)
        {
            return await _dBContext.Set<T>().AsNoTracking().FirstOrDefaultAsync(Condition);
        }

       
    }
}
