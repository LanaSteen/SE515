using eCom.infrastructure.Data;
using eCOM.Domain.Interfaces;
using eCOM.Domain.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCom.infrastructure.Repositories
{
	public class BagRepository : IBagRepository
	{

		private readonly eComDbContext _context;
		public BagRepository(eComDbContext context)
		{
			_context = context;
		}


		public void AddBag(Bag bag)
		{
			_context.Bags.Add(bag);
			//_context.SaveChanges();
		}

		public void DeleteBag(int id)
		{
			var existingBag = GetBagById(id);	
			_context.Bags.Remove(existingBag);
		}

		public List<Bag> GetAllBags()
		{
			var bags = _context.Bags.ToList();
			return bags;
		}

		public List<Bag> GetAllBagsWithCategory()
		{
			var bags = _context.Bags.Include(b => b.Category).ToList();

			return bags;
		}

		public 	Bag GetBagById(int id)
		{
			var existingBag = _context.Bags.Find(id);
			return existingBag;
		}

		public	void UpdateBag(Bag bag)
		{
			var existingBag = GetBagById(bag.Id);

			_context.Entry(existingBag).CurrentValues.SetValues(bag);

		}
	}
}
