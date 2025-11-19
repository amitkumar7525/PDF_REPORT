using PDF_REPORT.Entities;

namespace PDF_REPORT.DTOs
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public DateTime DateOfJoining { get; set; }
        public int DeptID { get; set; }
        public int PositionID { get; set; }
    }
}
