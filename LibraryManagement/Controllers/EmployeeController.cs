using LibraryManagement.Models;
using LibraryManagement.Service;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class EmployeeController : Controller
    {
        private readonly EmployeeService service;
        public EmployeeController(EmployeeService _service)
        { 
            this.service = _service;
        
        }

        [HttpGet]
        public async Task<IEnumerable<Employee>> GetAll()
        {
            IEnumerable<Employee> emp =  await service.GetAll();
            return emp;
            
        }

        [HttpGet("/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await service.GetById(id);
            if(employee == null)
            {
                return NotFound("Record not found!");
            }
            else
            {
                return Ok(employee);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Add(Employee employee)
        {
            var emp = await service.Add(employee);
            return Ok(emp);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Employee employee, int id)
        {
            var emp = await service.Update(employee, id);
            if (emp != null)
            {
                return Ok("Record for ID " + id + " is updated successfully!");
            }
            else
            {
                return BadRequest("Record not updated successfully!");
            }

        }


       
        
            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
               return await service.Delete(id)
                ? NoContent()
                : NotFound();

               
            }

        }

    }

