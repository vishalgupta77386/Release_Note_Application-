using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc;
using ReleaseNote_API.Interfaces;
using ReleaseNote_API.Models;

namespace ReleaseNote_API.Controllers
{
    public class ServerController : Controller
    {
        private readonly IServerRepository _repository;

        public ServerController(IServerRepository repository)
        {
            _repository = repository;
        }
        public IActionResult Index()
        {
            return View();
        }


        [HttpGet("GetAllServer")]
        public IActionResult GetAllServers()
        {
            try
            {
                return Ok(_repository.GetAllServers());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        [HttpGet("{id}")]
        public IActionResult GetServerById(int id)
        {
            var data = _repository.GetServerById(id);

            if (data == null)
                return NotFound("Server not found");

            return Ok(data);
        }


        [HttpPost("InsertServer")]
        public IActionResult InsertServer(Server server)
        {
            server.CreatedDate = DateTime.Now;

            _repository.InsertServer(server);

            return Ok("Server inserted successfully");
        }


        [HttpPut("UpdateServer/{id}")]
        public IActionResult UpdateServer(int id, Server server)
        {
            if (id != server.Id)
                return BadRequest();

            _repository.UpdateServer(server);

            return Ok(new
            {
                message = "Server Updated Successfully"
            });
        }


        [HttpDelete("DeleteServer/{id}")]
        public IActionResult DeleteServer(int id)
        {
            _repository.DeleteServer(id);

            return Ok("Server deleted successfully");
        }


        [HttpGet("GetByClient/{clientId}")]
        public IActionResult GetServerByClientId(int clientId)
        {
            var data = _repository.GetServerByClientId(clientId);

            if (!data.Any())
                return NotFound();

            return Ok(data);
        }



    }
}
