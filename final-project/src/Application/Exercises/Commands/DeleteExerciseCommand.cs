using Application.Common.Interfaces.Repositories;
using Application.Exercises.Exceptions;
using Domain.Exercises;
using LanguageExt;
using MediatR;

namespace Application.Exercises.Commands;

public record DeleteExerciseCommand : IRequest<Either<ExerciseException, Exercise>>
{
    public required Guid ExerciseId { get; init; }
}

public class DeleteExerciseCommandHandler(IExerciseRepository exerciseRepository)
    : IRequestHandler<DeleteExerciseCommand, Either<ExerciseException, Exercise>>
{
    public async Task<Either<ExerciseException, Exercise>> Handle(
        DeleteExerciseCommand request,
        CancellationToken cancellationToken
    )
    {
        var exerciseId = new ExerciseId(request.ExerciseId);
        var existing = await exerciseRepository.GetByIdAsync(exerciseId, cancellationToken);

        return await existing.MatchAsync(
            exercise => DeleteEntity(exercise, cancellationToken),
            () => Task.FromResult<Either<ExerciseException, Exercise>>(
                new ExerciseNotFoundException(exerciseId)
            )
        );
    }

    private async Task<Either<ExerciseException, Exercise>> DeleteEntity(
        Exercise exercise,
        CancellationToken cancellationToken
    )
    {
        try
        {
            return await exerciseRepository.DeleteAsync(exercise, cancellationToken);
        }
        catch (Exception ex)
        {
            return new UnhandledExerciseException(exercise.Id, ex);
        }
    }
}
