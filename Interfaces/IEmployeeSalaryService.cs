using PDF_REPORT.DTOs;

namespace PDF_REPORT.Interfaces
{
    public interface IEmployeeSalaryService

    {

        Task<IEnumerable<EmployeeSalaryHistoryDto>> GetAllAsync();

        Task<IEnumerable<EmployeeSalaryHistoryDto>> GetByEmployeeIdAsync(int employeeId);

        Task AddSalaryAsync(EmployeeSalaryHistoryDto dto);

        Task AddBulkSalariesAsync(IEnumerable<EmployeeSalaryHistoryDto> dtoList);

    }

}
