using System;
using System.Collections.Generic;
using System.Text;

namespace eCOM.Domain.Models.Entities
{
	public class Category
	{
		public int Id { get; set; }
		public string Name { get; set; }

		public string Description { get; set; }

		public ICollection<Bag> Bags { get; set; }

	}
}
