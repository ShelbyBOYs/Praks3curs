using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AvtoCars.Application.Dtos;
using AvtoCars.Application.Interfaces;
using AvtoCars.Application.Mappers;
using Microsoft.Extensions.Caching.Memory;

namespace AvtoCars.Application.Services
{
    public class GetCarService:IGetCarService
    {
        private ICarRepository _carRepository;
        private readonly IMemoryCache _cache;

        public GetCarService(ICarRepository carRepository, IMemoryCache cache)
        {
            _carRepository = carRepository;
            _cache = cache;
        }

        public async Task<CarDto?> GetCar(Guid id)
        {

            var key = $"car:{id}";

            if (_cache.TryGetValue(key, out CarDto? cached))
            {
                Console.WriteLine($"[КЕШ] авто {id} взято з кешу");
                return cached;
            }

            Console.WriteLine($"[БАЗА] авто {id} взято з бази");
            var car = await _carRepository.GetByID(id);

            if(car == null)
            {
                return null;
            }

            var dto = car.ToDto();
            _cache.Set(key, dto, TimeSpan.FromSeconds(60));
            return dto;

        } 

    }
}
