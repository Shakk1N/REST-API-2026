namespace Application.Common.Interfaces;

public interface IEmailSendingService
{
    Task SendAsync(string email, string subject, string body, CancellationToken cancellationToken);
}
