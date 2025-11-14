using System.ComponentModel.DataAnnotations.Schema;

namespace CShark_lab12.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int? Age { get; set; } = 18;
        public string? Competence { get; set; }
        //public Experiment? Experiment { get; set; }
        //public int? ExperimentId { get; set; }
    }
}
