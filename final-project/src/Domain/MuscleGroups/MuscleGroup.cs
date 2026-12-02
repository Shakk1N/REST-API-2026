using Domain.Exercises;

namespace Domain.MuscleGroups;

public class MuscleGroup
{
    public MuscleGroupId Id { get; }
    public string Name { get; private set; }
    public DateTime CreatedAt { get; }

    public ICollection<ExerciseMuscleGroup>? Exercises { get; private set; } = [];

    private MuscleGroup(MuscleGroupId id, string name, DateTime createdAt)
    {
        Id = id;
        Name = name;
        CreatedAt = createdAt;
    }

    public static MuscleGroup New(MuscleGroupId id, string name) =>
        new(id, name, DateTime.UtcNow);
}
