using FluentValidation;
using VEOPACE.Application.DTOs;

namespace VEOPACE.Application.Validators;

public class CreateWorkoutDtoValidator : AbstractValidator<CreateWorkoutDto>
{
    public CreateWorkoutDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Date).NotEmpty();
        RuleFor(x => x.PlannedDistanceKm).GreaterThan(0);
        RuleFor(x => x.PlannedDuration).GreaterThan(TimeSpan.Zero);
    }
}