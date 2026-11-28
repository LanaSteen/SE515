using System;
using System.Collections.Generic;
using System.Text;
using eCOM.Domain.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace eCom.infrastructure.Data
{
	public class eComDbContext : DbContext
	{


		public DbSet<Bag> Bags { get; set; }
		public DbSet<Category> Categories { get; set; }

		public eComDbContext(DbContextOptions<eComDbContext> options) : base(options)
		{
		}


		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			base.OnConfiguring(optionsBuilder);
			optionsBuilder.UseSqlServer();
		}

		//protected override void OnModelCreating(ModelBuilder modelBuilder)
		//{
		//	base.OnModelCreating(modelBuilder);
		//}
	}
}
