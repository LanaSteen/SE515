using eCom.Application.Services.Interfaces;
using eCOM.Domain.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace eCom.WebApp.Pages.Bags
{
    public class IndexModel : PageModel
    {
        private readonly IBagService _bagService;

        public IndexModel(IBagService bagService)
		{
			_bagService = bagService;
		}

       public List<Bag> Bags { get; set; } = new List<Bag>();

		public IActionResult OnGet()
        {
			//Bags =  _bagService.GetAllBags();
            Bags = _bagService.GetAllBagsWithCategory();

			return Page();

		}
    }
}
