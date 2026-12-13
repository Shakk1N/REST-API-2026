using FluentValidation;

namespace Application.Exercises.Commands;

public class UploadExerciseImageCommandValidator : AbstractValidator<UploadExerciseImageCommand>
{
    public UploadExerciseImageCommandValidator()
    {
        RuleFor(x => x.ExerciseId).NotEmpty();
        RuleFor(x => x.OriginalName).NotEmpty().MaximumLength(255);
        RuleFor(x => x.FileStream).NotNull();
    }
}
