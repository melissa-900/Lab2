using FluentValidation;
using Lab1Api.Dtos;

namespace Lab1Api.Validators;

public class TagInputDtoValidator : AbstractValidator<TagInputDto>
{
    private static readonly string[] AllowedCategories = ["Genre", "Theme", "Feature", "User Tag"];

    public TagInputDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tag name is required.")
            .Length(2, 50).WithMessage("Tag name must be between 2 and 50 characters.")
            .Matches(@"^[\p{L}0-9\s\-]+$").WithMessage("Tag name can contain only letters, digits, spaces, and hyphens.");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Tag category is required.")
            .Must(c => AllowedCategories.Contains(c, StringComparer.Ordinal))
            .WithMessage($"Category must be one of the following: {string.Join(", ", AllowedCategories)}.");
    }
}