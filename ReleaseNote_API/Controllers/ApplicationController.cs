using Microsoft.AspNetCore.Mvc;
using ReleaseNote_API.Interfaces;
using ReleaseNote_API.Models;

namespace ReleaseNote_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationController : ControllerBase
    {
        private readonly IApplicationRepository _repository;

        public ApplicationController(
            IApplicationRepository repository)
        {
            _repository = repository;
        }


        [HttpGet]
        public IActionResult GetAllApplication()
        {
            try
            {
                var data = _repository.GetAll();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("{id}")]
        public IActionResult GetApplicationById(int id)
        {
            try
            {
                var data = _repository.GetById(id);

                if (data == null)
                    return NotFound("Application not found");

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        [HttpPost]
        public IActionResult Create(ApplicationDetails app)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                app.CreatedDate = DateTime.Now;

                _repository.Create(app);

                return Ok(new
                {
                    message = "Application Inserted Successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        [HttpPut("{id}")]
        public IActionResult Update(int id, ApplicationDetails app)
        {
            try
            {
                if (id != app.Id)
                    return BadRequest("ID Mismatch");

                var data = _repository.GetById(id);

                if (data == null)
                    return NotFound("Data Not Found");

                _repository.Update(app);

                return Ok(new
                {
                    message = "Application Updated Successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var data = _repository.GetById(id);

            if (data == null)
                return NotFound();

            _repository.Delete(id);

            return Ok(new
            {
                message = "Deleted Successfully"
            });
        }


        [HttpGet("GetApplicationsByCCF/{ccfId}")]
        public IActionResult GetApplicationsByCCF(int ccfId)
        {
            try
            {
                var applications =
                    _repository.GetApplicationsByCCF(ccfId);

                return Ok(applications);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }




    }
}