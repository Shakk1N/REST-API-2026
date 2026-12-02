namespace Domain.Exercises;

public class ExerciseImage
{
    public ExerciseImageId Id { get; }
    public string OriginalName { get; private set; }
    public ExerciseId ExerciseId { get; }
    public Exercise? Exercise { get; private set; }

    private ExerciseImage(ExerciseImageId id, string originalName, ExerciseId exerciseId)
    {
        Id = id;
        OriginalName = originalName;
        ExerciseId = exerciseId;
    }

    public static ExerciseImage New(ExerciseImageId id, string originalName, ExerciseId exerciseId) =>
        new(id, originalName, exerciseId);

    public string GetStoragePath() => $"{ExerciseId}/{Id}{Path.GetExtension(OriginalName)}";
}
