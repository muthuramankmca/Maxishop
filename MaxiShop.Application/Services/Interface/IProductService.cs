using MaxiShop.Application.DTO.Category;
using MaxiShop.Application.InputModel;
using MaxiShop.Application.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxiShop.Application.Services.Interface
{
    public interface IProductService
    {

        Task<PaginationVM<ProductDto>> GetPagination(PaginationInputModel pagination);
        Task<ProductDto> GetByIdAsync(int id);
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<IEnumerable<ProductDto>> GetAllByFilterAsync(int? CategoryId,int? brantId);
        Task<ProductDto> CreateAsync(CreateProductDto createProductDto);

        Task UpdateAsync(UpdateProductDto updateProductDto);
        Task DeleteAsync(int id);
    }
}
