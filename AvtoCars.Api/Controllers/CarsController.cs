using AvtoCars.Application.Interfaces;
using AvtoCars.Application.Services;
using Microsoft.AspNetCore.Mvc;
using AvtoCars.Api.Models;
using AvtoCars.Application.Dtos;


namespace AvtoCars.Api.Controllers
{

    [ApiController]
    [Route("api/cars")]
    public class CarsController : ControllerBase
    {
        private readonly IAddCarService _carServices;
        private readonly ISellCarService _sellCarServices;
        private readonly IGetCarService _getCarServices;

        public CarsController(IAddCarService carServices, ISellCarService sellServices, IGetCarService getcarService)
        {
            _carServices = carServices;
            _sellCarServices = sellServices;
            _getCarServices = getcarService;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AddCarRequest request)
        {
            var id = await _carServices.AddCar(request.VinCode, request.Price, request.Currency);
            return Ok(new { id });
        }
        [HttpPost("{id}/sell")]
        public async Task<IActionResult> Sell(Guid id)
        {
            await _sellCarServices.SellCar(id);
            return Ok();
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var car = await _getCarServices.GetCar(id);
            if(car == null)
            {
                return NotFound();
            }
            return Ok(car);
        }
        
    }
}
