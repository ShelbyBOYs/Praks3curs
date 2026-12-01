using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AvtoCars.Application.Event;
using AvtoCars.Application.Interfaces;
using AvtoCars.domain;

namespace AvtoCars.Application.Services
{
    
    public class SellCarServices:ISellCarService
    {
        private readonly ICarRepository _carRepository;
        private readonly IEventPublisher _publisher;

        public SellCarServices(ICarRepository carRepository, IEventPublisher publisher)
        {
            _carRepository = carRepository;
            _publisher = publisher;
        }

        public async Task SellCar(Guid carId)
        {
            Car? car = await _carRepository.GetByID(carId);

            if (car == null) 
            {
                throw new ArgumentException("Авто в базі немає!");
            }

            car.Sell();

            await _carRepository.Save(car);
            await _publisher.Publish(new CarSoldEvent(car.Vin));
        }
    }
}
