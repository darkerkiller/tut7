using System.Data.Entity;

namespace BasicMVCCampusProject.Models
{
    public class CampusDbContext : DbContext
    {
        public CampusDbContext() : base("name=CampusDbContext")
        {
        }

        public DbSet<UniversityCampus> UniversityCampuses { get; set; }
        public DbSet<Student> Students { get; set; }
    }
}