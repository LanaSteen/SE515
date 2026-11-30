using eCom.Application.Services.Interfaces;
using eCOM.Domain.Models.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace eCom.WebApp.Pages.Bags
{
    public class CreateModel : PageModel
    {


        private readonly IBagService _bagService;
		private readonly ICategoryService _categoryService;
		private readonly IValidator<Bag> _bagValidator;

		public CreateModel(IBagService bagService, ICategoryService categoryService, IValidator<Bag> bagValidator)
		{
			_bagService = bagService;
			_categoryService = categoryService;
			_bagValidator = bagValidator;
		}



		public List<Color> AvailableColors { get; } = Enum.GetValues(typeof(Color)).Cast<Color>().ToList();

		public List<SelectListItem> ColorOptions => AvailableColors.Select(c => new SelectListItem
		{
			Text = c.ToString(),
			Value = c.ToString()
		}).ToList();	

		[BindProperty]
        public Bag Bag { get; set; } = new Bag();


		//      public IActionResult OnPost()
		//{

		//	if (!ModelState.IsValid)
		//	{
		//		return Page();
		//	}

		//	_bagService.AddBag(Bag);
		//	return RedirectToPage("./Index");
		//}


		public IActionResult OnPost()
		{
			var validationResult = _bagValidator.Validate(Bag);

			if (!validationResult.IsValid)
			{

				foreach (var item in validationResult.Errors)
				{
					ModelState.AddModelError($"Bag {item.PropertyName}", item.ErrorMessage);
				}

				return Page();
			}

			_bagService.AddBag(Bag);
			return RedirectToPage("./Index");
		}


	


		public void OnGet()
        {
			GetCategories();

		}

		public List<Category> Categories { get; set; } = new List<Category>();
	    public List<SelectListItem> CategoryOptions { get; set; } = new List<SelectListItem>();

		private List<Category> GetCategories()
		{
			CategoryOptions = _categoryService.GetAllCategories().Select(c => new SelectListItem 
				 {
					 Text = $"{c.Name} - {c.Description}",
					 Value = c.Id.ToString()
				 }).ToList();

			return Categories;
		}

	}
}
