
using eCom.Domain.Interfaces;
using eCom.infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCom.infrastructure.Repositories
{
	public class UnitOfWork : IUnitOfWork
	{
		private readonly eComDbContext _context;
		public UnitOfWork(eComDbContext context)
		{
			_context = context;
		}


		public void SaveChanges()
		{
			_context.SaveChanges();
		}
	}
}
