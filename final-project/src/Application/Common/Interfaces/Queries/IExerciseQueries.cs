using Domain.Exercises;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IExerciseQueries
{
    Task<IReadOnlyList<Exercise>> GetAllAsync(CancellationToken cancellationToken);
    Task<Option<Exercise>> GetByIdAsync(ExerciseId id, CancellationToken cancellationToken);
}
