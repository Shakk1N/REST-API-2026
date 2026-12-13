using Domain.Exercises;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IExerciseRepository
{
    Task<Exercise> AddAsync(Exercise exercise, CancellationToken cancellationToken);
    Task<Exercise> UpdateAsync(Exercise exercise, CancellationToken cancellationToken);
    Task<Exercise> DeleteAsync(Exercise exercise, CancellationToken cancellationToken);
    Task<Option<Exercise>> GetByIdAsync(ExerciseId id, CancellationToken cancellationToken);
    Task<Option<Exercise>> GetByTitleAsync(string title, CancellationToken cancellationToken);
    Task<IApplicationDbTransaction> BeginTransactionAsync(CancellationToken cancellationToken);
}
