using eCOM.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCOM.Domain.Interfaces
{
	public interface ICategoryRepository
	{

		void AddCategory(Category category);
		void UpdateCategory(Category category);
		void DeleteCategory(int id);
		List<Category> GetAllCategories();
		Category GetCategoryById(int id);
	}
}
