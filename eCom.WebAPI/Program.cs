
using eCom.Application.Profiles;
using eCom.Application.Services.Implementations;
using eCom.Application.Services.Interfaces;
using eCom.Application.Validators;
using eCom.Domain.Interfaces;
using eCom.infrastructure.Data;
using eCom.infrastructure.Repositories;
using eCOM.Domain.Interfaces;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace eCom.WebAPI
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			// Add services to the container.




			//// for swagger 500 cyrcular error
			builder.Services.AddControllers();
			//	.AddJsonOptions(options =>
			//	{
			//		options.JsonSerializerOptions.PropertyNamingPolicy = null;
			//		options.JsonSerializerOptions.ReferenceHandler =
			//			ReferenceHandler.IgnoreCycles;
			//	});
			////////




			// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
			//builder.Services.AddOpenApi();


			////// sawger added ++
			builder.Services.AddEndpointsApiExplorer();
			builder.Services.AddSwaggerGen();


			/////////////// for fluent validation +++ 
			// 1. ვალიდატორების რეგისტრაცია Assembly-დან
			builder.Services.AddValidatorsFromAssemblyContaining<BagValidator>();
			// 2. ModelState-თან დაკავშირება (რომ OnPost-ში ModelState.IsValid-მა შეამოწმოს FluentValidation წესები)
			builder.Services.AddFluentValidationAutoValidation();
			builder.Services.AddFluentValidationClientsideAdapters();
			/////////////// 



			//builder.Services.AddDbContext<eComDbContext>(options =>
			//options.UseSqlServer(
			//	"Server=LAPTOP-HE9JLDVE;Database=eComAppDb;Trusted_Connection=True;TrustServerCertificate=True;"
			//));



			//////// our services and context +++ 

			builder.Services.AddDbContext<eComDbContext>(options =>
				options.UseSqlServer(
				builder.Configuration.GetConnectionString("DefaultConnection")
				));

			builder.Services.AddScoped<IBagRepository, BagRepository>();
			builder.Services.AddScoped<IBagService, BagService>();
			builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
			builder.Services.AddScoped<ICategoryService, CategoryService>();

			builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
			 
			builder.Services.AddAutoMapper(x=>x.AddProfile<BagProfile>());



			///////////////////////  






			var app = builder.Build();

			// Configure the HTTP request pipeline.
			if (app.Environment.IsDevelopment())
			{
				app.UseSwagger();
				//////  swaged ++
				app.UseSwagger();
				app.UseSwaggerUI();
			}

			app.UseHttpsRedirection();

			app.UseAuthorization();


			app.MapControllers();

			app.Run();
		}
	}
}
