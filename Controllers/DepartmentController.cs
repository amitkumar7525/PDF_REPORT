using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PDF_REPORT.DTOs;
using PDF_REPORT.Entities;
using PDF_REPORT.Interfaces;

namespace PDF_REPORT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IGenericRepository<Department> _departmentRepo;

        public DepartmentController(IGenericRepository<Department> departmentRepo)
        {
            _departmentRepo = departmentRepo;
        }

        // GET: api/department
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var departments = await _departmentRepo.GetAllAsync();
            return Ok(departments);
        }

        // GET: api/department/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var dept = await _departmentRepo.GetByIdAsync(id);
            if (dept == null) return NotFound();
            return Ok(dept);
        }

        // POST: api/department
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDepartmentDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Department name cannot be empty.");

            var dept = new Department { Name = dto.Name };
            var created = await _departmentRepo.AddAsync(dept);
            return Ok(created);
        }

        // PUT: api/department/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateDepartmentDto dto)
        {
            var dept = await _departmentRepo.GetByIdAsync(id);
            if (dept == null) return NotFound();

            dept.Name = dto.Name;
            await _departmentRepo.UpdateAsync(dept);
            return Ok(dept);
        }

        // DELETE: api/department/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _departmentRepo.DeleteAsync(id);
            return NoContent();
        }

        // ✅ BULK UPLOAD
        // POST: api/department/bulk
        [HttpPost("bulk")]
        public async Task<IActionResult> BulkUpload([FromBody] BulkDepartmentDto bulkDto)
        {
            if (bulkDto.Departments == null || !bulkDto.Departments.Any())
                return BadRequest("No departments provided.");

            var departments = bulkDto.Departments
                .Where(d => !string.IsNullOrWhiteSpace(d.Name))
                .Select(d => new Department { Name = d.Name });

            await _departmentRepo.BulkInsertAsync(departments);
            return Ok(new { Message = "Bulk upload successful" });
        }
    }
}
