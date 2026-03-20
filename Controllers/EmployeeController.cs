using EmployeeManagementSystem.Models.ViewModels;
using EmployeeManagementSystem.Services.IServices;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeServices _services;
        public EmployeeController(IEmployeeServices services)
        {
            _services = services;
        }
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_services.GetAllEmp());
        }
        [HttpGet("departments")]
        public IActionResult GetDept()
        {
            var depts = _services.GetAllDept()
                         .Where(d => d.IsActive)
                         .ToList();

            return Ok(depts);
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                var emp = _services.GetEmp(id);
                if (emp == null)
                    return NotFound();
                return Ok(emp);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
        [HttpPost]
        public IActionResult Post(EmployeeVM emp)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                _services.AddEmp(emp);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPut("{id}")]
        public IActionResult Put(int id, EmployeeVM emp)
        {
            if (id != emp.Id)
                return BadRequest("ID mismatch");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                _services.UpdateEmp(emp);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                _services.DeleteEmp(id);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPatch("{id}/toggle-status")]
        public IActionResult ToggleStatus(int id)
        {
            try
            {
                var emp = _services.GetEmp(id);
                if (emp == null)
                    return NotFound();
                emp.IsActive = !emp.IsActive;
                _services.UpdateEmp(emp);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }       
    }
}
