using eCom.infrastructure.Data;
using eCOM.Domain.Interfaces;
using eCOM.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCom.infrastructure.Repositories
{
	public class CategoryRepository : ICategoryRepository
	{

		private readonly eComDbContext _context;
		public CategoryRepository(eComDbContext context)
		{
			_context = context;
		}


		public void AddCategory(Category category)
		{
			_context.Add(category);
		}

		public void DeleteCategory(int id)
		{
			var category = _context.Categories.Find(id);
			if (category != null)
			{
				_context.Remove(category);
			}
		}

		public List<Category> GetAllCategories()
		{
			return _context.Categories.ToList();
		}

		public Category GetCategoryById(int id)
		{
			return _context.Categories.Find(id);
		}

		public void UpdateCategory(Category category)
		{
			_context.Update(category);
		}
	}
}
