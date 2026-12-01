

namespace AvtoCars.Application.Interfaces
{
    public interface IEventPublisher<T>
    {
        Task Publish(T e);
    }
}
