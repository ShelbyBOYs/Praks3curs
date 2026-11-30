using AvtoCars.Application.Interfaces;
using AvtoCars.domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvtoCars.Application.Handlers
{
    public class StatsHandler : IEventHandler<CarSoldEvent>
    {
        public Task Handle(CarSoldEvent e)
        {
            Console.WriteLine($"Статистика: авто {e.Vin.Vin_} продано");
            return Task.CompletedTask;
        }
    }
}
