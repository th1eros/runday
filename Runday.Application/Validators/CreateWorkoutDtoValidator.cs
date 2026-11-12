using FluentValidation;
using Runday.Application.DTOs;

namespace Runday.Application.Validators;

public class CreateWorkoutDtoValidator : AbstractValidator<CreateWorkoutDto>
{
    public CreateWorkoutDtoValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Date).GreaterThan(DateTime.UtcNow);
        RuleFor(x => x.PlannedDistanceKm).GreaterThan(0);
        RuleFor(x => x.PlannedDuration).GreaterThan(TimeSpan.Zero);
    }
}