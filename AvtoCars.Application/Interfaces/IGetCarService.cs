using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AvtoCars.Application.Dtos; 

namespace AvtoCars.Application.Interfaces
{
    public interface IGetCarService
    {
        Task<CarDto> GetCar(Guid id);

    }
}
