using FluentValidation;
using MiniERP.Api.Common;
using MiniERP.Api.DTOs.Roles;

namespace MiniERP.Api.Validators;

public class AssignRoleValidator
    : AbstractValidator<AssignRoleDto>
{
    public AssignRoleValidator()
    {
        RuleFor(x => x.Role)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Role is required")
            .Must(BeAValidRole)
            .WithMessage("Role must be ADMIN, STAFF, MANAGER, or ACCOUNTANT");
    }

    private static bool BeAValidRole(string? role)
    {
        if (string.IsNullOrWhiteSpace(role))
        {
            return false;
        }

        var normalized = role.Trim().ToUpperInvariant();

        return SystemRoles.All.Contains(normalized);
    }
}
