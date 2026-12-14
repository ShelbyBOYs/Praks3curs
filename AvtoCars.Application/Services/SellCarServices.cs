
using AvtoCars.Application.Interfaces;
using AvtoCars.domain;
using Microsoft.Extensions.Caching.Memory;

namespace AvtoCars.Application.Services
{
    
    public class SellCarServices:ISellCarService
    {
        private readonly ICarRepository _carRepository;
        private readonly IEventPublisher<CarSoldEvent> _publisher;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMemoryCache _cache;

        public SellCarServices(ICarRepository carRepository, IEventPublisher<CarSoldEvent> publisher, IUnitOfWork unitOfWork, IMemoryCache cache)
        {
            _carRepository = carRepository;
            _publisher = publisher;
            _unitOfWork = unitOfWork;
            _cache = cache;
        }

        public async Task SellCar(Guid carId)
        {
            Car? car = await _carRepository.GetByID(carId);

            if (car == null) 
            {
                throw new ArgumentException("Авто в базі немає!");
            }

            car.Sell();

             _carRepository.Update(car);
            await _unitOfWork.SaveChanges();
            _cache.Remove($"car:{car.Id}");
            await _publisher.Publish(new CarSoldEvent(car.Vin));
        }
    }
}
