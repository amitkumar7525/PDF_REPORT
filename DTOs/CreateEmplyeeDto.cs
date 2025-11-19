namespace PDF_REPORT.DTOs
{
    public class CreateEmplyeeDto
    {public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Mobile { get; set; }
        public int DeptID { get; set; }
        public int PositionID { get; set; }
        public DateTime DateOfJoining { get; set; } 
    }
}
