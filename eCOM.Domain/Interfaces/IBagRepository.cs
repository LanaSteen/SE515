using eCOM.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCOM.Domain.Interfaces
{
	public interface IBagRepository
	{


		public void AddBag(Bag bag);
		public List<Bag> GetAllBags();

		public Bag GetBagById(int id);

		public void UpdateBag(Bag bag);

		public void DeleteBag(int id);
		public List<Bag> GetAllBagsWithCategory();
	}
}
