using MaxiShop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MaxiShop.Domain.Contracts
{
    public interface IGenericRepository<T> where T : BaseModel
    {
        Task<T> CreateAsync(T Entity);
        Task DeleteAsync(T Entity);
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetBYIdAsync(Expression<Func<T, bool>> Condition);
    }
}
