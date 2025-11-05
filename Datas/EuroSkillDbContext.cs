using Microsoft.EntityFrameworkCore;

namespace Euroskill2018.Datas;

public class EuroSkillDbContext : DbContext
{
    public EuroSkillDbContext(DbContextOptions<EuroSkillDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<Versenyzo> Versenyzok { get; set; }
    public DbSet<Szakma> Szakmak { get; set; }
    public DbSet<Orszag> Orszagok { get; set; }
}