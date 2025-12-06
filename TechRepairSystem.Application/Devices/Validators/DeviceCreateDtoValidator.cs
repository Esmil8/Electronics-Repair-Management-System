using FluentValidation;
using TechRepairSystem.Application.Devices.DTOs;

namespace TechRepairSystem.Application.Devices.Validators;

public class DeviceCreateDtoValidator : AbstractValidator<DeviceCreateDto>
{
    public DeviceCreateDtoValidator()
    {
        RuleFor(x => x.Brand)
            .NotEmpty()
            .MaximumLength(120);

        RuleFor(x => x.Model)
            .NotEmpty()
            .MaximumLength(120);

        RuleFor(x => x.ClientId)
            .GreaterThan(0);
    }
}
