using Domain.MuscleGroups;

namespace Application.MuscleGroups.Exceptions;

public abstract class MuscleGroupException(
    MuscleGroupId muscleGroupId,
    string message,
    Exception? innerException = null
) : Exception(message, innerException)
{
    public MuscleGroupId MuscleGroupId { get; } = muscleGroupId;
}

public class MuscleGroupAlreadyExistsException(MuscleGroupId muscleGroupId)
    : MuscleGroupException(muscleGroupId, $"Muscle group already exists under id {muscleGroupId}");

public class MuscleGroupNotFoundException(MuscleGroupId muscleGroupId)
    : MuscleGroupException(muscleGroupId, $"Muscle group under id {muscleGroupId} not found");

public class UnhandledMuscleGroupException(MuscleGroupId muscleGroupId, Exception innerException)
    : MuscleGroupException(
        muscleGroupId,
        $"Unexpected error occurred for muscle group {muscleGroupId}",
        innerException
    );
