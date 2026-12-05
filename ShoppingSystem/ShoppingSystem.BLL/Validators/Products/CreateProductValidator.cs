using FluentValidation;
using ShoppingSystem.BLL.DTOs.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingSystem.BLL.Validators.Products
{
    public class CreateProductValidator : AbstractValidator<CreateProductDTO>
    {
        public CreateProductValidator() 
        {
            RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150);

            RuleFor(x => x.Description)
                .MaximumLength(1000);

            RuleFor(x => x.SKU)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.Price)
                .GreaterThan(0);

            RuleFor(x => x.Quantity)
                .GreaterThanOrEqualTo(0);

        }
    }
}
