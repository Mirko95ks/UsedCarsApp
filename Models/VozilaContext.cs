using Microsoft.EntityFrameworkCore;

namespace UsedCarsApp.Models
{
    public class VozilaContext : DbContext
    {
        public DbSet<Auto> Vozila {  get; set; }

        public VozilaContext()
        {
        }

        public VozilaContext(DbContextOptions<VozilaContext> options)
            : base(options)
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Vozila;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False");
        }
    }
}
