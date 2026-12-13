using Domain.MuscleGroups;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IMuscleGroupQueries
{
    Task<IReadOnlyList<MuscleGroup>> GetAllAsync(CancellationToken cancellationToken);
    Task<Option<MuscleGroup>> GetByIdAsync(MuscleGroupId id, CancellationToken cancellationToken);
}
