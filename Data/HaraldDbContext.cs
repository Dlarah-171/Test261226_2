using Microsoft.EntityFrameworkCore;
using Test261226.Model;

namespace Test261226_2.Data
{
    public class HaraldDbContext : DbContext
    {
        public HaraldDbContext(DbContextOptions<HaraldDbContext> options)
            : base(options)
        {
        }

        public DbSet<Person> Personen => Set<Person>();
    }
}
