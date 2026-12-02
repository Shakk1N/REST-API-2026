namespace Domain.Exercises;

public class Exercise
{
    public ExerciseId Id { get; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; private set; }
    public ExerciseAttributes Attributes { get; private set; }

    public ICollection<ExerciseMuscleGroup>? MuscleGroups { get; private set; } = [];
    public ICollection<ExerciseImage>? Images { get; private set; } = [];

    private Exercise()
    {
        Id = ExerciseId.Empty();
        Title = string.Empty;
        Description = string.Empty;
        Attributes = ExerciseAttributes.Empty();
    }

    private Exercise(
        ExerciseId id,
        string title,
        string description,
        DateTime createdAt,
        ExerciseAttributes attributes
    )
    {
        Id = id;
        Title = title;
        Description = description;
        CreatedAt = createdAt;
        Attributes = attributes;
    }

    public static Exercise New(
        ExerciseId id,
        string title,
        string description,
        ExerciseAttributes? attributes = null
    )
    {
        return new Exercise(
            id,
            title,
            description,
            DateTime.UtcNow,
            attributes ?? ExerciseAttributes.Empty()
        );
    }

    public void UpdateDetails(
        string title,
        string description,
        ExerciseAttributes? attributes
    )
    {
        Title = title;
        Description = description;
        Attributes = attributes ?? ExerciseAttributes.Empty();
        UpdatedAt = DateTime.UtcNow;
    }
}
