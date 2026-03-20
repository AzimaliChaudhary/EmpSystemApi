using EmployeeManagementSystem.Models.ViewModels;
using EmployeeManagementSystem.Services.IServices;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : Controller
    {
        private readonly IDepartmentServices _services;
        public DepartmentController(IDepartmentServices services)
        {
            _services = services;
        }
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_services.GetAllDept());
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                var dept = _services.GetDept(id);
                if (dept == null)
                    return NotFound();
                return Ok(dept);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
        [HttpPost]
        public IActionResult Post(DepartmentVM dept)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                _services.AddDept(dept);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPut("{id}")]
        public IActionResult Put(int id, DepartmentVM dept)
        {
            if (id != dept.Id)
                return BadRequest("ID mismatch");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                _services.UpdateDept(dept);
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
                _services.DeleteDept(id);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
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
                var dept = _services.GetDept(id);
                if (dept == null)
                    return NotFound();
                dept.IsActive = !dept.IsActive;
                _services.UpdateDept(dept);
                return Ok(new { isActive = dept.IsActive });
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
