namespace SharedKernel.App.Abstractions.Services;

public interface IEmailing
{
    Task SendAsync(string email, string subject, string message);
}
