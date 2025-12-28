using AutoMapper;
using MaxiShop.Application.DTO.Category;
using MaxiShop.Application.InputModel;
using MaxiShop.Application.Services.Interface;
using MaxiShop.Application.ViewModel;
using MaxiShop.Domain.Contracts;
using MaxiShop.Domain.Models;
using MaxiShop.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxiShop.Application.Services
{
    public class ProductService : IProductService
    {

        private readonly IProductRepository _ProductRepository;
        private readonly IPaginationService<ProductDto,Product> _PaginationService;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository ProductRepository, IMapper mapper, IPaginationService<ProductDto, Product> _paginationService)
        {
            _ProductRepository = ProductRepository;
            _PaginationService = _paginationService;
            _mapper = mapper;
        }


        //public async Task<ProductDto> CreateAsync(CreateProductDto createProductDto)
        //{
        //    //var product = _mapper.Map<Product>(createProductDto);
        //    //var CreatedEntity = await _ProductRepository.CreateAsync(product);
        //    //var Entity = _mapper.Map<ProductDto>(CreatedEntity);

        //    //return Entity;





        //}

        public async Task<ProductDto> CreateAsync(CreateProductDto createProductDto)
        {
            var product = _mapper.Map<Product>(createProductDto);
            await _ProductRepository.CreateAsync(product);

            // ⭐ Direct-ஆ GetByIdAsync use பண்ணுங்க (service method-ஐ reuse)
            return await GetByIdAsync(product.Id);
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _ProductRepository.GetBYIdAsync(x => x.Id == id);
            await _ProductRepository.DeleteAsync(product);
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var products = await _ProductRepository.GetAllProductsAsync();

            return _mapper.Map<List<ProductDto>>(products);

        }

        public async Task<IEnumerable<ProductDto>> GetAllByFilterAsync(int? CategoryId, int? brantId)
        {
            var Data = await _ProductRepository.GetAllProductsAsync();
            IEnumerable<Product> query = Data;
            if (CategoryId > 0)
            {
                query = query.Where(x => x.CategoryID == CategoryId);
            }
            if (brantId > 0)
            {
                query = query.Where(x => x.BrandID == brantId);
            }
            var Result = _mapper.Map<List<ProductDto>>(query);
            return Result;
        }

        public async Task<ProductDto> GetByIdAsync(int id)
        {
            var products = await _ProductRepository.GetDetailsAsync(id);
            return _mapper.Map<ProductDto>(products);

        }

        public async Task<PaginationVM<ProductDto>> GetPagination(PaginationInputModel pagination)
        {
            var source = await _ProductRepository.GetAllProductsAsync();
            var result = _PaginationService.GetPaginationData(source, pagination);

            return result;
        }

        public async Task UpdateAsync(UpdateProductDto updateBrandDto)
        {

            var products = _mapper.Map<Product>(updateBrandDto);
            await _ProductRepository.UpdateAsync(products);
        }


    }
}
