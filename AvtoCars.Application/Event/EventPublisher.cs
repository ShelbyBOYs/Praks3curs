using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AvtoCars.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;


namespace AvtoCars.Application.Event
{
    public class EventPublisher
    {
        private readonly IServiceProvider _sp;

        public EventPublisher(IServiceProvider sp)
        {
            _sp = sp;
        }

        public async Task Publish<CarSoldEvent>(CarSoldEvent e)
        {
            var handlers = _sp.GetServices<IEventHandler<CarSoldEvent>>();
            foreach (var h in handlers)
            {
                await h.Handle(e);

            }

        }
    }
}
