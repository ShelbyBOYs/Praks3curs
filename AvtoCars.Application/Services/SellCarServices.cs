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
    
    public class SellCarServices
    {
        private readonly ICarRepository _carRepository;
        private readonly EventPublisher _publisher;

        public SellCarServices(ICarRepository carRepository, EventPublisher publisher)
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
