using eCOM.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCOM.Domain.Models.DTOs
{
	public class CreateBagDTO
	{
		public string ProductCode { get; set; }
		public string Description { get; set; }

		public Color Color { get; set; }

		public int CategoryId { get; set; }
	}
}
