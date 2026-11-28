using eCOM.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCom.Application.Services.Interfaces
{
	public interface ICategoryService
	{
		void AddCategory(Category category);
		void DeleteCategory(int id);
		List<Category> GetAllCategories();
		Category GetCategoryById(int id);


	}
}
