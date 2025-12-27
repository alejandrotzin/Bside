using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.AJV.API.Application.Dtos.Area;
using PruebaTecnica.AJV.API.Application.Interfaces;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PruebaTecnica.AJV.API.UI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AreaController : ControllerBase
    {
        private readonly IAreaService _areaService;

        public AreaController(IAreaService areaService) {
            _areaService = areaService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult>GetByIdAsync(int id)
        {
            var data = await _areaService.GetByIdAsync(id);

            return Ok(data);
        }


        [HttpGet]
        public async Task<IActionResult>GetAsync([FromQuery]AreaFilterDto dto)
        {
            var data = await _areaService.GetAllAsync(dto);
            return Ok(data);
        }


        [HttpPost]
        public async Task<IActionResult> PostAsync(AreaCreateDto dto)
        {
            var res = await _areaService.CreateAsync(dto);
            return Ok(res);
        }

        
        [HttpPut]
        public async Task<IActionResult> PutAsync(AreaUpdateDto dto)
        {
            var res = await _areaService.UpdateAsync(dto);
            return res ? Ok() : BadRequest();
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var res = await _areaService.DeleteAsync(id);
            return res ? Ok() : BadRequest();
        }
    }
}
