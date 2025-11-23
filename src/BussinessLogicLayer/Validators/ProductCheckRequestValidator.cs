

using BussinessLogicLayer.DTO;
using FluentValidation;

namespace BussinessLogicLayer.Validators
{
    public sealed class ProductCheckRequestValidator : AbstractValidator<ProductEnumerableRequest>
    {
        public ProductCheckRequestValidator()
        {
            RuleFor(request => request.ProductIds)
                .NotNull().WithMessage("ProductIds cannot be null.")
                .Must(ids => ids.Any()).WithMessage("ProductIds cannot be empty.");
        }
    }
}
