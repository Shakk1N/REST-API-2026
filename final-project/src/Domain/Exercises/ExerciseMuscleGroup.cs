using Domain.MuscleGroups;

namespace Domain.Exercises;

public class ExerciseMuscleGroup
{
    public MuscleGroupId MuscleGroupId { get; }
    public MuscleGroup? MuscleGroup { get; private set; }

    public ExerciseId ExerciseId { get; }
    public Exercise? Exercise { get; private set; }

    private ExerciseMuscleGroup(MuscleGroupId muscleGroupId, ExerciseId exerciseId)
    {
        MuscleGroupId = muscleGroupId;
        ExerciseId = exerciseId;
    }

    public static ExerciseMuscleGroup New(MuscleGroupId muscleGroupId, ExerciseId exerciseId) =>
        new(muscleGroupId, exerciseId);
}
