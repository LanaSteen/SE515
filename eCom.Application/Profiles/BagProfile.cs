using AutoMapper;
using eCOM.Domain.Models.DTOs;
using eCOM.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCom.Application.Profiles
{
	public class BagProfile :Profile

	{
		public BagProfile()
		{
			CreateMap<Bag, BagDTO>().ReverseMap();
			CreateMap<Bag, CreateBagDTO>().ReverseMap();
			CreateMap<Bag, UpdateBagDTO>().ReverseMap();
			CreateMap<Category, CategoryDTO>().ReverseMap();
		}


	}
}
