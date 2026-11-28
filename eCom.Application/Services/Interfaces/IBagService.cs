using eCOM.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCom.Application.Services.Interfaces
{
	public interface IBagService
	{

		
		void AddBag(Bag bag);
		List<Bag> GetAllBags();
		Bag GetBagById(int id);
		void UpdateBag(Bag bag);
		void DeleteBag(int id);
		List<Bag> GetAllBagsWithCategory();
	}
}
