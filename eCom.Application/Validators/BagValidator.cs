using eCOM.Domain.Models.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCom.Application.Validators
{
	public class BagValidator : AbstractValidator<Bag>
	{

		public BagValidator()
		{
			RuleFor(b => b.ProductCode)
				.NotEmpty().WithMessage("Product code is required.")
				.Length(5, 20).WithMessage("Product code must be between 5 and 20 characters.");
			RuleFor(b => b.Description)
				.NotEmpty().WithMessage("Description is required.")
				.MinimumLength(5).WithMessage("Description must be at least 5 characters long.");
			RuleFor(b => b.Color)
				.IsInEnum().WithMessage("Color must be a valid enum value.");
			RuleFor(b => b.CategoryId)
				.GreaterThan(0).WithMessage("Category ID must be greater than zero.");
		}	
	}
}
