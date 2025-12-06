using FluentValidation;
using TechRepairSystem.Application.Technicians.DTOs;

namespace TechRepairSystem.Application.Technicians.Validators;

public class TechnicianCreateDtoValidator : AbstractValidator<TechnicianCreateDto>
{
    public TechnicianCreateDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(120);

        RuleFor(x => x.Specialty)
            .NotEmpty()
            .MaximumLength(120);
    }
}
