namespace CShark_lab12.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int? Age { get; set; } = 18;
        public string? Competence { get; set; }
        public List<Experiment?> Experiments { get; set; } = new();
    }
}
