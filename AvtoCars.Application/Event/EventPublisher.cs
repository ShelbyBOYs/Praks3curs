
using AvtoCars.Application.Interfaces;



namespace AvtoCars.Application.Event
{
    public class EventPublisher<T> : IEventPublisher<T>
    {
        private readonly IEnumerable<IEventHandler<T>> _hendlers;

        public EventPublisher(IEnumerable<IEventHandler<T>>handlers)
        {
            _hendlers = handlers;
        }

        public async Task Publish(T e)
        {
            
            foreach (var h in _hendlers)
            {
                await h.Handle(e);

            }

        }
    }
}
