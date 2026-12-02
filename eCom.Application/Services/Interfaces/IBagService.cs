using eCOM.Domain.Models.DTOs;
using eCOM.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCom.Application.Services.Interfaces
{
	public interface IBagService
	{

		
		void AddBag(CreateBagDTO bag);
		List<BagDTO> GetAllBags();
		BagDTO GetBagById(int id);
		void UpdateBag(UpdateBagDTO bag);
		void DeleteBag(int id);
		List<BagDTO> GetAllBagsWithCategory();
	}
}
