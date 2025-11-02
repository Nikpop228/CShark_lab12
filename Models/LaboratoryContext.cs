using Microsoft.EntityFrameworkCore;

namespace CShark_lab12.Models
{
    public class LaboratoryContext : DbContext
    {
        public DbSet<Experiment> Experiments { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public LaboratoryContext() { }
        public LaboratoryContext(DbContextOptions options) : base(options) { }
    }
}
