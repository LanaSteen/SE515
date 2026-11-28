using eCom.Application.Services.Interfaces;
using eCOM.Domain.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace eCom.WebApp.Pages.Bags
{
    public class CreateModel : PageModel
    {


        private readonly IBagService _bagService;

        public CreateModel(IBagService bagService)
		{
			_bagService = bagService;
		}



		public List<Color> AvailableColors { get; } = Enum.GetValues(typeof(Color)).Cast<Color>().ToList();

		public List<SelectListItem> ColorOptions => AvailableColors.Select(c => new SelectListItem
		{
			Text = c.ToString(),
			Value = c.ToString()
		}).ToList();	

		[BindProperty]
        public Bag Bag { get; set; } = new Bag();


        public IActionResult OnPost()
		{

			if (!ModelState.IsValid)
			{
				return Page();
			}

			_bagService.AddBag(Bag);
			return RedirectToPage("./Index");
		}

		public void OnGet()
        {
        }
    }
}
