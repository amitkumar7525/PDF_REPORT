namespace PDF_REPORT.DTOs
{
    public class CreateEmployeeSalaryDto
    {
        public int EmployeeId { get; set; }
        public int month { get; set; }
        public int year { get; set; }
        public Decimal SalaryAmount { get; set; } = new Decimal();
    }
}
