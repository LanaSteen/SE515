using eCOM.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCOM.Domain.Models.DTOs
{
	public class BagDTO
	{
		public int Id { get; set; }

		//[Required ]

		public string ProductCode { get; set; }

		//[MinLength(5)] 


		public string Description { get; set; }

		public Color Color { get; set; }

		public int CategoryId { get; set; }

		public CategoryDTO Category { get; set; }
	}
}
