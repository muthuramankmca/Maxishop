using AutoMapper;
using MaxiShop.Application.DTO.Category;
using MaxiShop.Application.Services.Interface;
using MaxiShop.Domain.Common;
using MaxiShop.Domain.Contracts;
using MaxiShop.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace MaxiShop.Application.Services
{


    public class CategoryServices : ICategoryService
    {

        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;


      
        public CategoryServices(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }
        public async Task<CategoryDto> CreateAsync(CreateCategoryDto createCategoryDto)
        {
            var category = _mapper.Map<Category>(createCategoryDto);
            var CreatedEntity = await _categoryRepository.CreateAsync(category);
            var Entity = _mapper.Map<CategoryDto>(CreatedEntity);

            return Entity;

        }

        public async Task DeleteAsync(int id)
        {
            var category = await _categoryRepository.GetBYIdAsync(x => x.Id == id);
            await _categoryRepository.DeleteAsync(category);
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var Categories = await _categoryRepository.GetAllAsync();

            return _mapper.Map<List<CategoryDto>>(Categories);

        }

        public async Task<CategoryDto> GetByIdAsync(int id)
        {
            var category = await _categoryRepository.GetBYIdAsync(x => x.Id == id);
            return _mapper.Map<CategoryDto>(category);

        }

        public async Task UpdateAsync(UpdateCategoryDto updateCategoryDto)
        {

            var category = _mapper.Map<Category>(updateCategoryDto);
            await _categoryRepository.UpdateAsync(category);
        }

      
    }
}
