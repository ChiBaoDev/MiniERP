using FluentValidation;
using MiniERP.Api.Common;
using MiniERP.Api.DTOs.Payments;

namespace MiniERP.Api.Validators;

public class PaymentCreateValidator
    : AbstractValidator<PaymentCreateDto>
{
    public PaymentCreateValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithMessage("Payment amount must be greater than 0");

        RuleFor(x => x.PaymentMethod)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Payment method is required")
            .Must(BeAValidPaymentMethod)
            .WithMessage("Payment method must be Cash or Bank Transfer");

        RuleFor(x => x.Note)
            .MaximumLength(500)
            .WithMessage("Note must not exceed 500 characters");
    }

    private static bool BeAValidPaymentMethod(string? paymentMethod)
    {
        if (string.IsNullOrWhiteSpace(paymentMethod))
        {
            return false;
        }

        var normalized = paymentMethod.Trim();

        return string.Equals(
                normalized,
                PaymentMethods.Cash,
                StringComparison.OrdinalIgnoreCase)
            || string.Equals(
                normalized,
                PaymentMethods.BankTransfer,
                StringComparison.OrdinalIgnoreCase);
    }
}
