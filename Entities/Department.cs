namespace PDF_REPORT.Entities
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<Position> Positions { get; set; }   
        public  ICollection<Employee> Employees { get; set; }   
    }
}
