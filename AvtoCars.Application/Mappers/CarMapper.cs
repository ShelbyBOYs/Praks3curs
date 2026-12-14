using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AvtoCars.Application.Dtos;
using AvtoCars.domain;

namespace AvtoCars.Application.Mappers
{
    public static class CarMapper
    {
        public static CarDto ToDto(this Car car)
        {
            return new CarDto(
                car.Id,
                car.Vin.Vin_,
                car.Price.Price,
                car.Price.Currency,
                car.IsSold
            );
        }

    }
}
