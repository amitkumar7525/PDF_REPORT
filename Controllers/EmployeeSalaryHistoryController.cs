using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PDF_REPORT.DTOs;
using PDF_REPORT.Entities;
using PDF_REPORT.Interfaces;

namespace PDF_REPORT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeSalaryController : ControllerBase
    {
        private readonly IEmployeeSalaryService _salaryService;

        public EmployeeSalaryController(IEmployeeSalaryService salaryService)
        {
            _salaryService = salaryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _salaryService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{employeeId}")]
        public async Task<IActionResult> GetByEmployeeId(int employeeId)
        {
            var result = await _salaryService.GetByEmployeeIdAsync(employeeId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddSalary([FromBody] EmployeeSalaryHistoryDto dto)
        {
            await _salaryService.AddSalaryAsync(dto);
            return Ok(new { message = "Salary record added successfully." });
        }

        [HttpPost("bulk")]
        public async Task<IActionResult> AddBulkSalaries([FromBody] IEnumerable<EmployeeSalaryHistoryDto> dtoList)
        {
            await _salaryService.AddBulkSalariesAsync(dtoList);
            return Ok(new { message = $"{dtoList.Count()} salary records added successfully." });
        }
    }
}