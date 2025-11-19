using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PDF_REPORT.DTOs;
using PDF_REPORT.Entities;
using PDF_REPORT.Interfaces;

namespace PDF_REPORT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IGenericRepository<Employee> _employeeRepo;
        public EmployeesController(IGenericRepository<Employee> employeeRepo)
        {
            _employeeRepo = employeeRepo;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _employeeRepo.GetAllAsync();
            return Ok(employees);
        }
        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromBody] CreateEmplyeeDto dto)
        {
            var employee = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                DeptID = dto.DeptID,
                Mobile = dto.Mobile,
                DateOfJoining = dto.DateOfJoining,
                PositionID = dto.PositionID
            };
            await _employeeRepo.AddAsync(employee);
            return Ok(employee);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var emp = await _employeeRepo.GetByIdAsync(id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateEmplyeeDto dto)
        {
            var emp = await _employeeRepo.GetByIdAsync(id);
            if (emp == null) return NotFound();
            emp.Name = dto.Name;
            emp.Email = dto.Email;
            emp.DeptID = dto.DeptID;
            emp.Mobile = dto.Mobile;
            emp.DateOfJoining = dto.DateOfJoining;
            emp.PositionID = dto.PositionID;
            await _employeeRepo.UpdateAsync(emp);
            return Ok(emp);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var emp = await _employeeRepo.GetByIdAsync(id);
            if (emp == null) return NotFound();
            await _employeeRepo.DeleteAsync(id);
            return NoContent();


        }
        [HttpPost("bulk-insert")]
        public async Task<IActionResult> BulkInsert([FromBody] IEnumerable<CreateEmplyeeDto> dtos)
        {
            var employees = dtos.Select(dto => new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                DeptID = dto.DeptID,
                Mobile = dto.Mobile,
                DateOfJoining = dto.DateOfJoining,
                PositionID = dto.PositionID
            });
            await _employeeRepo.BulkInsertAsync(employees);
            return Ok();
        }

    }
}
