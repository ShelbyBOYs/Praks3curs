using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvtoCars.Application.Dtos
{
   public record CarDto(Guid Id, string Vin, decimal Price, string Currency, bool IsSold);
}
