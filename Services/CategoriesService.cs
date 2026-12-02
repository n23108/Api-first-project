using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using DTOs;
namespace Services
{
    public class CategoriesService : ICategoriesService
    {
        private readonly ICategoriesRepository _categoriesRepository;

        public CategoriesService(ICategoriesRepository categoriesRepository)
        {
            _categoriesRepository = categoriesRepository;
            
        }

        public async Task AddCategory(CategoriesDto category)
        {
            await _categoriesRepository.AddCategory(category);
        }

        public async Task<IEnumerable<CategoriesDto>> GetAllCategories()
        {
            return await _categoriesRepository.GetAllCategories();
        }

        public async Task<CategoriesDto> GetCategory(int id)
        {
            return await _categoriesRepository.GetCategory(id);
        }

        public async Task UpdateCategory(int id, CategoriesDto updateCategoryDetails)
        {
            await _categoriesRepository.UpdateCategory(id, updateCategoryDetails);
        }
    }
}