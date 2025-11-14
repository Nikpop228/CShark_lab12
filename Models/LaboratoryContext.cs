using Microsoft.EntityFrameworkCore;

namespace CShark_lab12.Models
{
    public class LaboratoryContext : DbContext
    {
        public DbSet<Experiment> Experiments { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public LaboratoryContext() { Database.EnsureCreated(); }
        public LaboratoryContext(DbContextOptions options) : base(options) { Database.EnsureCreated(); }
//        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Server=localhost;Database=laboratory;Trusted_Connection=True; TrustServerCertificate=True");

    }
}
