# Лабораторна робота №3. Інтеграційні тести для Web API

## Тема: Спортзал (Сутність: `Exercise`)

# Мета роботи:

## Навчитися писати інтеграційні тести, які перевіряють застосунок цілком: від HTTP-запиту до запису в базі даних.

## Опанувати WebApplicationFactory<TEntryPoint> : запуск застосунку всередині тестового процесу та підміну його залежностей.

## Запускати для тестів справжній PostgreSQL у Docker-контейнері за допомогою Testcontainers.

## Зрозуміти життєвий цикл тестів у xUnit: спільні ресурси (fixtures),підготовка та очищення даних.

## Організувати тестові дані так, щоб кожен тест був незалежним від інших.

```
1.
[xUnit.net 00:00:09.82]   Finished:    Api.Tests.Integration
  Api.Tests.Integration test net10.0 succeeded (10.8s)

Test summary: total: 8, failed: 0, succeeded: 8, skipped: 0, duration: 12.1s
Build succeeded with 5 warning(s) in 14.7s

```
```
2.
[xUnit.net 00:00:09.30]   Finished:    Api.Tests.Integration
  Api.Tests.Integration test net10.0 succeeded (10.4s)

Test summary: total: 1, failed: 0, succeeded: 1, skipped: 0, duration: 12.4s
Build succeeded with 5 warning(s) in 15.1s

```
```
3.
[xUnit.net 00:00:06.69]   Finished:    Api.Tests.Integration
  Api.Tests.Integration test net10.0 failed with 1 error(s) (7.6s)
    /home/shak1n/Documents/dev/REST-API-2026/Lab-03/tests/Api.Tests.Integration/Exercises/ExercisesControllerTests.cs(137): error TESTERROR: 
      Api.Tests.Integration.Exercises.ExercisesControllerTests.ShouldUpdateExercise (95ms): Error Message: Expected dbExercise!.Name to be a match with the expectation, but it differs at index 0:
         ↓ (actual)
        "Second test exercise"
        "Third test exercise"
         ↑ (expected)
      Stack Trace:
         at FluentAssertions.Primitives.StringAssertions`1.Be(String expected, String because, Object[] becauseArgs)
         at Api.Tests.Integration.Exercises.ExercisesControllerTests.ShouldUpdateExercise() in /home/shak1n/Documents/dev/REST-API-2026/Lab-03/tests/Api.Tests.Integration/Exercises/ExercisesControllerTests.cs:line 137
      --- End of stack trace from previous location ---

Test summary: total: 8, failed: 1, succeeded: 7, skipped: 0, duration: 9.3s
Build failed with 1 error(s) and 5 warning(s) in 16.0s

```