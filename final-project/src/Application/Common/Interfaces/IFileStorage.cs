namespace Application.Common.Interfaces;

public interface IFileStorage
{
    Task UploadAsync(Stream stream, string filePath, CancellationToken cancellationToken);
}
