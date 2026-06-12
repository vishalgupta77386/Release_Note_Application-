using Microsoft.AspNetCore.Mvc;
using ReleaseNote_API.Interfaces;

namespace ReleaseNote_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        private readonly ITicketRepository _repository;

        public TicketController(
            ITicketRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult>
            GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50)
        {
            try
            {
                var data =
                    await _repository
                    .GetAll(page, pageSize);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult>
            GetById(int id)
        {
            var ticket =
                await _repository
                .GetById(id);

            if (ticket == null)
                return NotFound();

            return Ok(ticket);
        }
    }
}