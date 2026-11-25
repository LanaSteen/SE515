using System;
using System.Collections.Generic;
using System.Text;

namespace eCom.Domain.Interfaces
{
	public interface IUnitOfWork
	{
		void SaveChanges();
	}
}
