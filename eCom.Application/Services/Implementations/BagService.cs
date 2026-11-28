
using eCom.Application.Services.Interfaces;
using eCom.Domain.Interfaces;
using eCOM.Domain.Interfaces;
using eCOM.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCom.Application.Services.Implementations
{
	public class BagService : IBagService
	{

		private readonly IBagRepository _bagRepository;
		private readonly IUnitOfWork _unitOfWork;

		public BagService(IBagRepository bagRepository, IUnitOfWork unitOfWork)
		{
			_bagRepository = bagRepository;
			_unitOfWork = unitOfWork;
		}

		public void AddBag(Bag bag)
		{
			if (bag == null)
			{
				throw new ArgumentNullException(nameof(bag));	
			}
			_bagRepository.AddBag(bag);
			_unitOfWork.SaveChanges();
		}

		public void DeleteBag(int id)
		{
			_bagRepository.DeleteBag(id);
			_unitOfWork.SaveChanges();
		}

		public List<Bag> GetAllBags()
		{
			return _bagRepository.GetAllBags();
		}

		public List<Bag> GetAllBagsWithCategory()
		{
			return _bagRepository.GetAllBagsWithCategory();
		}

		public Bag GetBagById(int id)
		{
			return _bagRepository.GetBagById(id);
		}

		public void UpdateBag(Bag bag)
		{
			if (bag == null)
			{
				throw new ArgumentNullException(nameof(bag));
			}
			_bagRepository.UpdateBag(bag);
			_unitOfWork.SaveChanges();
		}
	}
}
