namespace SharedKernel.App.Abstractions.Services.Events;

public interface IAuditLogSubscriber
{
    void Subscribe<TPublisher>(TPublisher publisher) where TPublisher : ICrudPublisher;

    void UnSubscribe<TPublisher>(TPublisher publisher) where TPublisher : ICrudPublisher;

}