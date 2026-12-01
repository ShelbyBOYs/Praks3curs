using AvtoCars.Application.Interfaces;
using AvtoCars.Application.Services;
using Microsoft.AspNetCore.Mvc;
using AvtoCars.Api.Models;


namespace AvtoCars.Api.Controllers
{

    [ApiController]
    [Route("api/cars")]
    public class CarsController: ControllerBase
    {
        private readonly IAddCarService _carServices;
        private readonly ISellCarService _sellCarServices;

        public CarsController(IAddCarService carServices, ISellCarService sellServices)
        {
            _carServices = carServices;
            _sellCarServices = sellServices;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AddCarRequest request)
        {
           var id = await _carServices.AddCar(request.VinCode, request.Price, request.Currency);
            return Ok(new {id});
        }
        [HttpPost("{id}/sell")]
        public async Task<IActionResult> Sell(Guid id)
        {
            await _sellCarServices.SellCar(id);
            return Ok();
        }
       

    }
}
