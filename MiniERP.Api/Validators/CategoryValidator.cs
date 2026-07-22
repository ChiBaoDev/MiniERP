using FluentValidation;
using MiniERP.Api.DTOs.Categories;

namespace MiniERP.Api.Validators;

public class CategoryValidator
    : AbstractValidator<CategoryCreateDto>
{
    public CategoryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Category name is required");
    }
}

public class CategoryUpdateValidator
    : AbstractValidator<CategoryUpdateDto>
{
    public CategoryUpdateValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Category name is required");
    }
}
