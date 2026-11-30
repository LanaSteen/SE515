using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace eCOM.Domain.Models.Entities
{
	public class Bag
	{
		public int Id { get; set; }

		//[Required ]

		public string  ProductCode{ get; set; }

		//[MinLength(5)] 


		public string Description { get; set; }

		public Color Color { get; set; }

		public int CategoryId { get; set; }

		public Category Category { get; set; }
	}



	public enum Color
	{
		Red,
		Blue,
		Green,
		Yellow,
		Purple,
		Orange,
		Pink,
		Brown,
		Black,
		White
	}
}
