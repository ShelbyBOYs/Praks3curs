using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AvtoCars.Application.Dtos;
using AvtoCars.Application.Interfaces;
using AvtoCars.Application.Mappers;

namespace AvtoCars.Application.Services
{
    public class GetCarService:IGetCarService
    {
        private ICarRepository _carRepository;

        public GetCarService(ICarRepository carRepository)
        {
            _carRepository = carRepository;
        }

        public async Task<CarDto> GetCar(Guid id)
        {
            var car = await _carRepository.GetByID(id);
            if(car == null)
            {
                return null;
            }

            return car.ToDto();

        } 

    }
}
