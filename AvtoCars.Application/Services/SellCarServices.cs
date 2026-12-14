
using AvtoCars.Application.Interfaces;
using AvtoCars.domain;

namespace AvtoCars.Application.Services
{
    
    public class SellCarServices:ISellCarService
    {
        private readonly ICarRepository _carRepository;
        private readonly IEventPublisher<CarSoldEvent> _publisher;
        private readonly IUnitOfWork _unitOfWork;

        public SellCarServices(ICarRepository carRepository, IEventPublisher<CarSoldEvent> publisher, IUnitOfWork unitOfWork)
        {
            _carRepository = carRepository;
            _publisher = publisher;
            _unitOfWork = unitOfWork;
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
            await _publisher.Publish(new CarSoldEvent(car.Vin));
        }
    }
}
