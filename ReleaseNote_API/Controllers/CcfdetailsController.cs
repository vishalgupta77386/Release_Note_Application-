using Microsoft.AspNetCore.Mvc;
using ReleaseNote_API.Interfaces;

namespace ReleaseNote_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CcfdetailsController : ControllerBase
    {
        private readonly ICCFRepository _repository;

        public CcfdetailsController(ICCFRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _repository.GetAll();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var data = await _repository.GetById(id);

                if (data == null)
                    return NotFound();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}