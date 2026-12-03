using FluentValidation;
using Lab1Api.Dtos;

namespace Lab1Api.Validators;

public class GameInputDtoValidator : AbstractValidator<GameInputDto>
{
    public GameInputDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Game title is required.")
            .Must(title => !string.IsNullOrWhiteSpace(title)).WithMessage("Game title cannot consist only of whitespace.")
            .Length(1, 150).WithMessage("Game title must be between 1 and 150 characters.");

        RuleFor(x => x.ReleaseYear)
            .InclusiveBetween(1970, 2027)
            .WithMessage("Release year must be between 1970 and 2027.");

        RuleFor(x => x.Rating)
            .InclusiveBetween(0.0, 10.0).WithMessage("Rating must be between 0.0 and 10.0.")
            .Must(r => Math.Round(r, 1) == r).WithMessage("Rating must have at most one decimal place.");

        RuleFor(x => x.StudioIds)
            .NotEmpty().WithMessage("A game must have at least one developer studio.")
            .Must(ids => ids is not null && ids.All(id => id > 0))
            .WithMessage("All studio IDs must be positive integers.")
            .Must(ids => ids is not null && ids.Distinct().Count() == ids.Count)
            .WithMessage("Studio IDs must not contain duplicates.");

        RuleFor(x => x.TagIds)
            .NotNull().WithMessage("Tag IDs list is required (can be empty).")
            .Must(ids => ids is not null && ids.Count <= 20)
            .WithMessage("A game can have at most 20 tags.")
            .Must(ids => ids is not null && ids.All(id => id > 0))
            .WithMessage("All tag IDs must be positive integers.")
            .Must(ids => ids is not null && ids.Distinct().Count() == ids.Count)
            .WithMessage("Tag IDs must not contain duplicates.");
    }
}