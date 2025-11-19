using Microsoft.EntityFrameworkCore;
using PDF_REPORT.Data;
using PDF_REPORT.DTOs;
using PDF_REPORT.Entities;
using PDF_REPORT.Interfaces;

namespace PDF_REPORT.Services
{
    public class EmployeeSalaryService : IEmployeeSalaryService
    {
        private readonly ApplicationDbContext _db;

        public EmployeeSalaryService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<EmployeeSalaryHistoryDto>> GetAllAsync()
        {
            return await _db.EmployeeSalaryHistories
                .Select(x => new EmployeeSalaryHistoryDto
                {
                    employeeId = x.Id,
                    Year = x.Year,
                    Month = x.Month,
                    SalaryAmount = x.SalaryAmount
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<EmployeeSalaryHistoryDto>> GetByEmployeeIdAsync(int employeeId)
        {
            return await _db.EmployeeSalaryHistories
                .Where(x => x.Id == employeeId)
                .OrderBy(x => x.Year).ThenBy(x => x.Month)
                .Select(x => new EmployeeSalaryHistoryDto
                {
                  employeeId = x.Id,
                    Year = x.Year,
                    Month = x.Month,
                    SalaryAmount = x.SalaryAmount
                })
                .ToListAsync();
        }

        public async Task AddSalaryAsync(EmployeeSalaryHistoryDto dto)
        {
            var entity = new EmployeeSalaryHistory
            {
                Id = dto.employeeId,
                Year = dto.Year,
                Month = dto.Month,
                SalaryAmount = dto.SalaryAmount
            };

            _db.EmployeeSalaryHistories.Add(entity);
            await _db.SaveChangesAsync();
        }

        public async Task AddBulkSalariesAsync(IEnumerable<EmployeeSalaryHistoryDto> dtoList)
        {
            var entities = dtoList.Select(dto => new EmployeeSalaryHistory
            {
                Id = dto.employeeId,
                Year = dto.Year,
                Month = dto.Month,
                SalaryAmount = dto.SalaryAmount
            }).ToList();

            await _db.EmployeeSalaryHistories.AddRangeAsync(entities);
            await _db.SaveChangesAsync();
        }
    }
}
