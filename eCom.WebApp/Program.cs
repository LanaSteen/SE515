using eCom.Application.Services.Implementations;
using eCom.Application.Services.Interfaces;
using eCom.Domain.Interfaces;
using eCom.infrastructure.Data;
using eCom.infrastructure.Repositories;
using eCOM.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace eCom.WebApp
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			// Add services to the container.
			builder.Services.AddRazorPages();




			//builder.Services.AddDbContext<eComDbContext>(options =>
			//options.UseSqlServer(
			//	"Server=LAPTOP-HE9JLDVE;Database=eComAppDb;Trusted_Connection=True;TrustServerCertificate=True;"
			//));


			builder.Services.AddDbContext<eComDbContext>(options =>
				options.UseSqlServer(
				builder.Configuration.GetConnectionString("DefaultConnection")
				));

			builder.Services.AddScoped<IBagRepository, BagRepository>();
			builder.Services.AddScoped<IBagService, BagService>();
			builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
			builder.Services.AddScoped<ICategoryService, CategoryService>();

			builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();





			//builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

			//builder.Services.AddTransient<IBagRepository, BagRepository>();




			var app = builder.Build();

			// Configure the HTTP request pipeline.
			if (!app.Environment.IsDevelopment())
			{
				app.UseExceptionHandler("/Error");
				// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
				app.UseHsts();
			}

			app.UseHttpsRedirection();

			app.UseRouting();

			app.UseAuthorization();

			app.MapStaticAssets();
			app.MapRazorPages()
			   .WithStaticAssets();

			app.Run();
		}
	}
}
