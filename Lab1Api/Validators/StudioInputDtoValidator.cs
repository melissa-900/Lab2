using FluentValidation;
using Lab1Api.Dtos;

namespace Lab1Api.Validators;

public class StudioInputDtoValidator : AbstractValidator<StudioInputDto>
{
    public StudioInputDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Studio name is required.")
            .Must(name => !string.IsNullOrWhiteSpace(name)).WithMessage("Studio name cannot consist only of whitespace.")
            .Length(2, 100).WithMessage("Studio name must be between 2 and 100 characters.");

        RuleFor(x => x.Country)
            .NotEmpty().WithMessage("Country is required.")
            .Length(2, 60).WithMessage("Country must be between 2 and 60 characters.")
            .Matches(@"^[\p{L}\s\-]+$").WithMessage("Country must contain only letters, spaces, or hyphens.");

        RuleFor(x => x.FoundedYear)
            .InclusiveBetween(1950, 2026)
            .WithMessage("Founded year must be between 1950 and 2026.");
    }
}