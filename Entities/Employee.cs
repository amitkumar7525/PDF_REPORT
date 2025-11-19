namespace PDF_REPORT.Entities
{
    public class Employee
    { public int Id { get; set; }
        public string Name { get; set; }
        public string Mobile { get; set; } 
        public string Email { get; set; }
        public DateTime DateOfJoining { get; set; }
        public int DeptID { get; set; } 
        public Department Dept { get; set; }
        public int PositionID { get; set; }
        public Position Position { get; set; }
    }
}
