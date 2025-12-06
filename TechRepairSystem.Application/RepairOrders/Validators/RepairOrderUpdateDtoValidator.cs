using FluentValidation;
using TechRepairSystem.Application.RepairOrders.DTOs;
using TechRepairSystem.Domain.Enums;

namespace TechRepairSystem.Application.RepairOrders.Validators;

public class RepairOrderUpdateDtoValidator : AbstractValidator<RepairOrderUpdateDto>
{
    public RepairOrderUpdateDtoValidator()
    {
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(250);

        RuleFor(x => x.EstimatedCost)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(BeValidStatus)
            .WithMessage("Invalid status. Allowed: Pending, InProgress, Completed, Cancelled.");
    }

    private bool BeValidStatus(string status)
    {
        return Enum.TryParse(typeof(RepairOrderStatus), status, true, out _);
    }
}
