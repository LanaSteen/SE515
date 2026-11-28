using eCom.Application.Services.Interfaces;
using eCom.Domain.Interfaces;
using eCOM.Domain.Interfaces;
using eCOM.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCom.Application.Services.Implementations
{
	public  class CategoryService : ICategoryService
	{
		private readonly ICategoryRepository _categoryRepository;
		private readonly IUnitOfWork _unitOfWork;

		public CategoryService(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
		{
			_categoryRepository = categoryRepository;
			_unitOfWork = unitOfWork;
		}



		public void AddCategory(Category category)
		{
			if (category == null)
			{
				throw new ArgumentNullException(nameof(category));
			}
			_categoryRepository.AddCategory(category);
			_unitOfWork.SaveChanges();
		}

		public void DeleteCategory(int id)
		{
			if (id <= 0)
			{
				throw new ArgumentOutOfRangeException(nameof(id));
			}
			_categoryRepository.DeleteCategory(id);
			_unitOfWork.SaveChanges();
		}

		public List<Category> GetAllCategories()
		{
			return _categoryRepository.GetAllCategories();
		}


		public Category GetCategoryById(int id)
		{
			var cat = _categoryRepository.GetCategoryById(id);
			if (cat == null)
			{
				throw new ArgumentNullException(nameof(cat));
			}
			return cat;
		}
	}
}
