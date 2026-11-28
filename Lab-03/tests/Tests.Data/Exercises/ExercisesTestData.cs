using Domain.Exercises;

namespace Tests.Data.Exercises;

public static class ExercisesTestData
{
    public static Exercise FirstTestExercise() => Exercise.New(
        ExerciseId.New(),
        "First test exercise",
        500m,
        true,
        MuscleGroup.Chest);

    public static Exercise SecondTestExercise() => Exercise.New(
        ExerciseId.New(),
        "Second test exercise",
        350m,
        false,
        MuscleGroup.Legs);

    public static Exercise ThirdTestExercise() => Exercise.New(
        ExerciseId.New(),
        "Third test exercise",
        600m,
        true,
        MuscleGroup.Back);
}
