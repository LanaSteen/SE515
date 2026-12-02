using eCom.Application.Services.Interfaces;
using eCOM.Domain.Models.DTOs;
using eCOM.Domain.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eCom.WebAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class BagsController : ControllerBase
	{


		private readonly IBagService _bagService;
		public BagsController(IBagService bagService)
		{
			_bagService = bagService;
		}



		[HttpGet]
		//[ProducesResponseType(typeof(IEnumerable<Bag>), 200)]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public IActionResult GetAllBags() 
		{
			//var bags = _bagService.GetAllBags();
			var bags = _bagService.GetAllBagsWithCategory();
			return Ok(bags);


		}

		[HttpPost]
		public IActionResult AddBag(CreateBagDTO crBagDto)
		{
			_bagService.AddBag(crBagDto);
			return Created();
		}




	}
}
