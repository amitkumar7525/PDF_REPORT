namespace PDF_REPORT.Entities
{
    public class Position
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int DeptID { get; set; }  
        public Department Dept { get; set; }
        
    }
}
