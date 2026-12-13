using Domain.MuscleGroups;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IMuscleGroupRepository
{
    Task<MuscleGroup> AddAsync(MuscleGroup muscleGroup, CancellationToken cancellationToken);
    Task<Option<MuscleGroup>> GetByIdAsync(MuscleGroupId id, CancellationToken cancellationToken);
    Task<Option<MuscleGroup>> GetByNameAsync(string name, CancellationToken cancellationToken);
    Task<IReadOnlyList<MuscleGroup>> GetByIdsAsync(
        IReadOnlyList<MuscleGroupId> ids,
        CancellationToken cancellationToken
    );
}
