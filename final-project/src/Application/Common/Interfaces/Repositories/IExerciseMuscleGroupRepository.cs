using Domain.Exercises;

namespace Application.Common.Interfaces.Repositories;

public interface IExerciseMuscleGroupRepository
{
    Task AddRangeAsync(
        IReadOnlyList<ExerciseMuscleGroup> links,
        CancellationToken cancellationToken
    );
    Task RemoveRangeAsync(
        IReadOnlyList<ExerciseMuscleGroup> links,
        CancellationToken cancellationToken
    );
}
