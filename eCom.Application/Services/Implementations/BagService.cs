using AutoMapper;
using eCom.Application.Services.Interfaces;
using eCom.Domain.Interfaces;
using eCOM.Domain.Interfaces;
using eCOM.Domain.Models.DTOs;
using eCOM.Domain.Models.Entities;
//using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCom.Application.Services.Implementations
{
	public class BagService : IBagService
	{

		private readonly IBagRepository _bagRepository;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;

		public BagService(IBagRepository bagRepository, IUnitOfWork unitOfWork, IMapper mapper)
		{
			_bagRepository = bagRepository;
			_unitOfWork = unitOfWork;
			_mapper = mapper;
		}

		public void AddBag(CreateBagDTO bag)
		{
			if (bag == null)
			{
				throw new ArgumentNullException(nameof(bag));	
			}


			_bagRepository.AddBag(_mapper.Map<Bag>(bag));
			_unitOfWork.SaveChanges();
		}

		public void DeleteBag(int id)
		{
			_bagRepository.DeleteBag(id);
			_unitOfWork.SaveChanges();
		}

		public List<BagDTO> GetAllBags()
		{
			var bags = _bagRepository.GetAllBags().Select(p=>_mapper.Map<BagDTO>(p)).ToList();

			return bags;
		}

		public List<BagDTO> GetAllBagsWithCategory()
		{
			var bags = _bagRepository.GetAllBagsWithCategory().Select(p=>_mapper.Map<BagDTO>(p)).ToList();

			return bags;
		}

		public BagDTO GetBagById(int id)
		{
			var bag = _bagRepository.GetBagById(id);
			return _mapper.Map<BagDTO>(bag);
		}

		public void UpdateBag(UpdateBagDTO bag)
		{
			if (bag == null)
			{
				throw new ArgumentNullException(nameof(bag));
			}

			var bagDTO = _mapper.Map<Bag>(bag);
			_bagRepository.UpdateBag(bagDTO);
			_unitOfWork.SaveChanges();
		}
	}
}
