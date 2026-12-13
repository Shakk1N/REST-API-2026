using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Exercises.Exceptions;
using Domain.Exercises;
using LanguageExt;
using MediatR;

namespace Application.Exercises.Commands;

public record UploadExerciseImageCommand : IRequest<Either<ExerciseException, ExerciseImage>>
{
    public required Guid ExerciseId { get; init; }
    public required string OriginalName { get; init; }
    public required Stream FileStream { get; init; }
}

public class UploadExerciseImageCommandHandler(
    IExerciseRepository exerciseRepository,
    IExerciseImageRepository exerciseImageRepository,
    IFileStorage fileStorage
) : IRequestHandler<UploadExerciseImageCommand, Either<ExerciseException, ExerciseImage>>
{
    public async Task<Either<ExerciseException, ExerciseImage>> Handle(
        UploadExerciseImageCommand request,
        CancellationToken cancellationToken
    )
    {
        var exerciseId = new ExerciseId(request.ExerciseId);
        var existing = await exerciseRepository.GetByIdAsync(exerciseId, cancellationToken);

        return await existing.MatchAsync(
            exercise => UploadImage(exercise, request, cancellationToken),
            () => Task.FromResult<Either<ExerciseException, ExerciseImage>>(
                new ExerciseNotFoundException(exerciseId)
            )
        );
    }

    private async Task<Either<ExerciseException, ExerciseImage>> UploadImage(
        Exercise exercise,
        UploadExerciseImageCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var image = ExerciseImage.New(
                ExerciseImageId.New(),
                request.OriginalName,
                exercise.Id
            );

            await exerciseImageRepository.AddAsync(image, cancellationToken);
            await fileStorage.UploadAsync(
                request.FileStream,
                image.GetStoragePath(),
                cancellationToken
            );

            return image;
        }
        catch (Exception ex)
        {
            return new UnhandledExerciseException(exercise.Id, ex);
        }
    }
}
