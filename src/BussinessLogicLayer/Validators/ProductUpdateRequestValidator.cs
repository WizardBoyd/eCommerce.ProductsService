

using BussinessLogicLayer.DTO;
using FluentValidation;

namespace BussinessLogicLayer.Validators
{
    public class ProductUpdateRequestValidator : AbstractValidator<ProductUpdateRequest>
    {
        public ProductUpdateRequestValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty().WithMessage("Product ID is required.");
            RuleFor(x => x.ProductName)
                .NotEmpty().WithMessage("Product name is required.")
                .MaximumLength(100).WithMessage("Product name must not exceed 100 characters.");
            RuleFor(x => x.UnitPrice)
                .GreaterThanOrEqualTo(0).When(x => x.UnitPrice.HasValue)
                .WithMessage("Unit price must be a non-negative value.");
            RuleFor(x => x.QuantityInStock)
                .GreaterThanOrEqualTo(0).When(x => x.QuantityInStock.HasValue)
                .WithMessage("Quantity in stock must be a non-negative value.");
        }
    }
}
