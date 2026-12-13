using Application.Common.Interfaces.Repositories;
using Application.MuscleGroups.Exceptions;
using Domain.MuscleGroups;
using LanguageExt;
using MediatR;

namespace Application.MuscleGroups.Commands;

public record CreateMuscleGroupCommand : IRequest<Either<MuscleGroupException, MuscleGroup>>
{
    public required string Name { get; init; }
}

public class CreateMuscleGroupCommandHandler(IMuscleGroupRepository muscleGroupRepository)
    : IRequestHandler<CreateMuscleGroupCommand, Either<MuscleGroupException, MuscleGroup>>
{
    public async Task<Either<MuscleGroupException, MuscleGroup>> Handle(
        CreateMuscleGroupCommand request,
        CancellationToken cancellationToken
    )
    {
        var existing = await muscleGroupRepository.GetByNameAsync(request.Name, cancellationToken);

        return await existing.MatchAsync(
            mg => Task.FromResult<Either<MuscleGroupException, MuscleGroup>>(
                new MuscleGroupAlreadyExistsException(mg.Id)
            ),
            () => CreateEntity(request, cancellationToken)
        );
    }

    private async Task<Either<MuscleGroupException, MuscleGroup>> CreateEntity(
        CreateMuscleGroupCommand request,
        CancellationToken cancellationToken
    )
    {
        var id = MuscleGroupId.New();
        try
        {
            var entity = MuscleGroup.New(id, request.Name);
            return await muscleGroupRepository.AddAsync(entity, cancellationToken);
        }
        catch (Exception ex)
        {
            return new UnhandledMuscleGroupException(id, ex);
        }
    }
}
