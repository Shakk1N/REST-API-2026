using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Exercises;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Exercises;
using Xunit;

namespace Api.Tests.Integration.Exercises;

public class ExercisesControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Exercise _firstTestExercise;
    private readonly Exercise _secondTestExercise;
    private readonly Exercise _thirdTestExercise;

    private readonly string _createExerciseRoute;
    private readonly string _updateExerciseRoute;

    public ExercisesControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestExercise = ExercisesTestData.FirstTestExercise();
        _secondTestExercise = ExercisesTestData.SecondTestExercise();
        _thirdTestExercise = ExercisesTestData.ThirdTestExercise();

        _createExerciseRoute = "exercises";
        _updateExerciseRoute = $"exercises/{_secondTestExercise.Id}";
    }

    public async Task InitializeAsync()
    {
        await Context.Exercises.AddAsync(_secondTestExercise);
        await Context.SaveChangesAsync();
        // Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Exercises.RemoveRange(Context.Exercises);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ShouldCreateExercise()
    {
        // Arrange
        var request = new CreateExerciseDto(
            Name: _firstTestExercise.Name,
            CaloriesPerHour: _firstTestExercise.CaloriesPerHour,
            RequiresEquipment: _firstTestExercise.RequiresEquipment,
            MuscleGroup: _firstTestExercise.MuscleGroup);

        // Act
        var response = await Client.PostAsJsonAsync(_createExerciseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var responseDto = await response.Content.ReadFromJsonAsync<ExerciseDto>();
        responseDto.Should().NotBeNull();

        var dbExercise = await Context.Exercises.FirstOrDefaultAsync(x => x.Id == new ExerciseId(responseDto!.Id));
        dbExercise.Should().NotBeNull();
        dbExercise!.Name.Should().Be(_firstTestExercise.Name);
        dbExercise.CaloriesPerHour.Should().Be(_firstTestExercise.CaloriesPerHour);
        dbExercise.RequiresEquipment.Should().Be(_firstTestExercise.RequiresEquipment);
        dbExercise.MuscleGroup.Should().Be(_firstTestExercise.MuscleGroup);
    }

    [Fact]
    public async Task ShouldNotCreateExerciseBecauseNameAlreadyTaken()
    {
        // Arrange
        var request = new CreateExerciseDto(
            Name: _secondTestExercise.Name,
            CaloriesPerHour: _secondTestExercise.CaloriesPerHour,
            RequiresEquipment: _secondTestExercise.RequiresEquipment,
            MuscleGroup: _secondTestExercise.MuscleGroup);

        // Act
        var response = await Client.PostAsJsonAsync(_createExerciseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbExercise = await Context.Exercises.SingleAsync(x => x.Name == _secondTestExercise.Name);
        dbExercise.Id.Should().Be(_secondTestExercise.Id);
    }

    [Fact]
    public async Task ShouldNotCreateExerciseBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateExerciseDto(
            Name: "",
            CaloriesPerHour: -50m,
            RequiresEquipment: false,
            MuscleGroup: (MuscleGroup)999);

        var initialCount = await Context.Exercises.CountAsync();

        // Act
        var response = await Client.PostAsJsonAsync(_createExerciseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var finalCount = await Context.Exercises.CountAsync();
        finalCount.Should().Be(initialCount);
    }

    [Fact]
    public async Task ShouldUpdateExercise()
    {
        // Arrange
        var request = new UpdateExerciseDto(
            Name: _thirdTestExercise.Name,
            CaloriesPerHour: _thirdTestExercise.CaloriesPerHour,
            RequiresEquipment: _thirdTestExercise.RequiresEquipment,
            MuscleGroup: _thirdTestExercise.MuscleGroup);

        // Act
        var response = await Client.PutAsJsonAsync(_updateExerciseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var responseDto = await response.Content.ReadFromJsonAsync<ExerciseDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_secondTestExercise.Id.Value);

        var dbExercise = await Context.Exercises.FirstOrDefaultAsync(x => x.Id == _secondTestExercise.Id);
        dbExercise.Should().NotBeNull();
        dbExercise!.Name.Should().Be(_thirdTestExercise.Name);
        dbExercise.CaloriesPerHour.Should().Be(_thirdTestExercise.CaloriesPerHour);
        dbExercise.RequiresEquipment.Should().Be(_thirdTestExercise.RequiresEquipment);
        dbExercise.MuscleGroup.Should().Be(_thirdTestExercise.MuscleGroup);
    }

    [Fact]
    public async Task ShouldNotUpdateExerciseBecauseNameAlreadyTaken()
    {
        // Arrange
        var anotherExercise = _firstTestExercise;
        await Context.Exercises.AddAsync(anotherExercise);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var request = new UpdateExerciseDto(
            Name: anotherExercise.Name,
            CaloriesPerHour: _secondTestExercise.CaloriesPerHour,
            RequiresEquipment: _secondTestExercise.RequiresEquipment,
            MuscleGroup: _secondTestExercise.MuscleGroup);

        // Act
        var response = await Client.PutAsJsonAsync(_updateExerciseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbSecondExercise = await Context.Exercises.FirstOrDefaultAsync(x => x.Id == _secondTestExercise.Id);
        dbSecondExercise.Should().NotBeNull();
        dbSecondExercise!.Name.Should().Be(_secondTestExercise.Name);

        var dbAnotherExercise = await Context.Exercises.FirstOrDefaultAsync(x => x.Id == anotherExercise.Id);
        dbAnotherExercise.Should().NotBeNull();
        dbAnotherExercise!.Name.Should().Be(anotherExercise.Name);
    }

    [Fact]
    public async Task ShouldNotUpdateExerciseBecauseExerciseNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var request = new UpdateExerciseDto(
            Name: "Non-existent exercise",
            CaloriesPerHour: 100m,
            RequiresEquipment: false,
            MuscleGroup: MuscleGroup.Chest);

        // Act
        var response = await Client.PutAsJsonAsync($"exercises/{nonExistentId}", request);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteExercise()
    {
        // Act
        var response = await Client.DeleteAsync($"exercises/{_secondTestExercise.Id}");

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbExercise = await Context.Exercises.FirstOrDefaultAsync(x => x.Id == _secondTestExercise.Id);
        dbExercise.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotDeleteExerciseBecauseExerciseNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"exercises/{nonExistentId}");

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var existingExercise = await Context.Exercises.FirstOrDefaultAsync(x => x.Id == _secondTestExercise.Id);
        existingExercise.Should().NotBeNull();
    }
}
