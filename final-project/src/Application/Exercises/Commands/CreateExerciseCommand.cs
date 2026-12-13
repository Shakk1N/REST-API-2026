using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Exercises.Exceptions;
using Domain.Exercises;
using Domain.MuscleGroups;
using LanguageExt;
using MediatR;

namespace Application.Exercises.Commands;

public record CreateExerciseCommand : IRequest<Either<ExerciseException, Exercise>>
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyList<Guid> MuscleGroupIds { get; init; }
    public ExerciseAttributes? Attributes { get; init; }
}

public class CreateExerciseCommandHandler(
    IExerciseRepository exerciseRepository,
    IMuscleGroupRepository muscleGroupRepository,
    IExerciseMuscleGroupRepository exerciseMuscleGroupRepository,
    IEmailSendingService emailSendingService
) : IRequestHandler<CreateExerciseCommand, Either<ExerciseException, Exercise>>
{
    public async Task<Either<ExerciseException, Exercise>> Handle(
        CreateExerciseCommand request,
        CancellationToken cancellationToken
    )
    {
        var existing = await exerciseRepository.GetByTitleAsync(request.Title, cancellationToken);

        return await existing.MatchAsync(
            e => Task.FromResult<Either<ExerciseException, Exercise>>(
                new ExerciseAlreadyExistsException(e.Id)
            ),
            () => CreateEntity(request, cancellationToken)
        );
    }

    private async Task<Either<ExerciseException, Exercise>> CreateEntity(
        CreateExerciseCommand request,
        CancellationToken cancellationToken
    )
    {
        var exerciseId = ExerciseId.New();
        try
        {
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
                return new ExerciseMuscleGroupsNotFoundException(exerciseId, missingGroupIds);
            }

            var exercise = Exercise.New(
                exerciseId,
                request.Title,
                request.Description,
                request.Attributes
            );

            await exerciseRepository.AddAsync(exercise, cancellationToken);

            var links = requestedGroupIds
                .Select(groupId => ExerciseMuscleGroup.New(groupId, exercise.Id))
                .ToList();

            await exerciseMuscleGroupRepository.AddRangeAsync(links, cancellationToken);

            await emailSendingService.SendAsync(
                "admin@gym.local",
                "New Exercise Created",
                $"Exercise '{exercise.Title}' was created.",
                cancellationToken
            );

            return (await exerciseRepository.GetByIdAsync(exercise.Id, cancellationToken))
                .IfNone(exercise);
        }
        catch (Exception ex)
        {
            return new UnhandledExerciseException(exerciseId, ex);
        }
    }
}
