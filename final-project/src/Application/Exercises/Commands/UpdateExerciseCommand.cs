using Application.Common.Interfaces.Repositories;
using Application.Exercises.Exceptions;
using Domain.Exercises;
using Domain.MuscleGroups;
using LanguageExt;
using MediatR;

namespace Application.Exercises.Commands;

public record UpdateExerciseCommand : IRequest<Either<ExerciseException, Exercise>>
{
    public required Guid ExerciseId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyList<Guid> MuscleGroupIds { get; init; }
    public ExerciseAttributes? Attributes { get; init; }
}

public class UpdateExerciseCommandHandler(
    IExerciseRepository exerciseRepository,
    IMuscleGroupRepository muscleGroupRepository,
    IExerciseMuscleGroupRepository exerciseMuscleGroupRepository
) : IRequestHandler<UpdateExerciseCommand, Either<ExerciseException, Exercise>>
{
    public async Task<Either<ExerciseException, Exercise>> Handle(
        UpdateExerciseCommand request,
        CancellationToken cancellationToken
    )
    {
        var exerciseId = new ExerciseId(request.ExerciseId);

        await using var transaction = await exerciseRepository.BeginTransactionAsync(
            cancellationToken
        );

        try
        {
            var existingExercise = await exerciseRepository.GetByIdAsync(
                exerciseId,
                cancellationToken
            );

            var result = await existingExercise.MatchAsync(
                exercise => UpdateEntity(exercise, request, cancellationToken),
                () => Task.FromResult<Either<ExerciseException, Exercise>>(
                    new ExerciseNotFoundException(exerciseId)
                )
            );

            if (result.IsRight)
            {
                await transaction.CommitAsync(cancellationToken);
            }
            else
            {
                await transaction.RollbackAsync(cancellationToken);
            }

            return result;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new UnhandledExerciseException(exerciseId, ex);
        }
    }

    private async Task<Either<ExerciseException, Exercise>> UpdateEntity(
        Exercise exercise,
        UpdateExerciseCommand request,
        CancellationToken cancellationToken
    )
    {
        var existingByTitle = await exerciseRepository.GetByTitleAsync(
            request.Title,
            cancellationToken
        );

        var titleConflict = existingByTitle.Match(
            other => other.Id != exercise.Id,
            () => false
        );

        if (titleConflict)
        {
            return new ExerciseAlreadyExistsException(exercise.Id);
        }

        var requestedGroupIds = request.MuscleGroupIds
            .Distinct()
            .Select(id => new MuscleGroupId(id))
            .ToList();

        var foundGroups = await muscleGroupRepository.GetByIdsAsync(
            requestedGroupIds,
            cancellationToken
        );

        var foundGroupIds = foundGroups.Select(g => g.Id).ToHashSet();
        var missingGroupIds = requestedGroupIds
            .Where(id => !foundGroupIds.Contains(id))
            .ToList();

        if (missingGroupIds.Count > 0)
        {
            return new ExerciseMuscleGroupsNotFoundException(exercise.Id, missingGroupIds);
        }

        exercise.UpdateDetails(request.Title, request.Description, request.Attributes);
        await exerciseRepository.UpdateAsync(exercise, cancellationToken);

        var currentLinks = exercise.MuscleGroups?.ToList() ?? [];
        var currentGroupIds = currentLinks.Select(l => l.MuscleGroupId).ToHashSet();
        var requestedSet = requestedGroupIds.ToHashSet();

        var linksToRemove = currentLinks
            .Where(l => !requestedSet.Contains(l.MuscleGroupId))
            .ToList();

        var linksToAdd = requestedGroupIds
            .Where(id => !currentGroupIds.Contains(id))
            .Select(id => ExerciseMuscleGroup.New(id, exercise.Id))
            .ToList();

        if (linksToRemove.Count > 0)
        {
            await exerciseMuscleGroupRepository.RemoveRangeAsync(linksToRemove, cancellationToken);
        }

        if (linksToAdd.Count > 0)
        {
            await exerciseMuscleGroupRepository.AddRangeAsync(linksToAdd, cancellationToken);
        }

        return (await exerciseRepository.GetByIdAsync(exercise.Id, cancellationToken))
            .IfNone(exercise);
    }
}
