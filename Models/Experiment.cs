namespace CShark_lab12.Models
{
    public class Experiment
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; } = null;
        public DateOnly? DateOnly { get; set; }
        public int? RoomId { get; set; }
        public Room? Room { get; set; }
        public Employee? Employee { get; set; } 
        public int? EmployeeId { get; set; }
        //public List<Employee?> Employees { get; set; } = new();
    }
}
