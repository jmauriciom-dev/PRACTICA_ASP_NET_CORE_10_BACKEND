using FluentValidation;
using ECommerceApi.DTOs;
namespace ECommerceApi.DTOs
{
    public class CreateProductDtoValidator: AbstractValidator<CreateProductoDto>
    {
        public CreateProductDtoValidator()
        {
            RuleFor(x => x.Nombre)
                .NotEmpty()
                .MaximumLength(100);
            RuleFor(x => x.Descripcion)
                .MaximumLength(500);
            RuleFor(x => x.Precio)
                .GreaterThan(0);
            RuleFor(x => x.stock)
                .GreaterThanOrEqualTo(0);

        }



    }
}
