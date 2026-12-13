using Domain.Exercises;

namespace Application.Common.Interfaces.Repositories;

public interface IExerciseImageRepository
{
    Task<ExerciseImage> AddAsync(ExerciseImage image, CancellationToken cancellationToken);
}
