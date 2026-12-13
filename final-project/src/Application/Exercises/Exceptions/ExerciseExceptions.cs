using Domain.Exercises;
using Domain.MuscleGroups;

namespace Application.Exercises.Exceptions;

public abstract class ExerciseException(
    ExerciseId exerciseId,
    string message,
    Exception? innerException = null
) : Exception(message, innerException)
{
    public ExerciseId ExerciseId { get; } = exerciseId;
}

public class ExerciseAlreadyExistsException(ExerciseId exerciseId)
    : ExerciseException(exerciseId, $"Exercise already exists under id {exerciseId}");

public class ExerciseNotFoundException(ExerciseId exerciseId)
    : ExerciseException(exerciseId, $"Exercise under id {exerciseId} not found");

public class ExerciseMuscleGroupsNotFoundException(
    ExerciseId exerciseId,
    IReadOnlyList<MuscleGroupId> missingMuscleGroupIds
)
    : ExerciseException(
        exerciseId,
        $"Muscle groups not found: {string.Join(", ", missingMuscleGroupIds.Select(x => x.Value))}"
    )
{
    public IReadOnlyList<MuscleGroupId> MissingMuscleGroupIds { get; } = missingMuscleGroupIds;
}

public class UnhandledExerciseException(ExerciseId exerciseId, Exception innerException)
    : ExerciseException(
        exerciseId,
        $"Unexpected error occurred for exercise {exerciseId}",
        innerException
    );
