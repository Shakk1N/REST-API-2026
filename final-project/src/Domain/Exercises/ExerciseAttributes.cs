namespace Domain.Exercises;

public record ExerciseAttributes
{
    public decimal? CaloriesPerHour { get; init; }
    public bool? RequiresEquipment { get; init; }
    public string? Difficulty { get; init; }
    public string? EquipmentName { get; init; }

    public static ExerciseAttributes Empty() => new();
}
