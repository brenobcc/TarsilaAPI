namespace TarsilaAPI.Data;
using Microsoft.EntityFrameworkCore;
using TarsilaAPI.Models;

public class TarsilaContext : DbContext
{
    public TarsilaContext(DbContextOptions<TarsilaContext> options) : base(options) { }

    public DbSet<Artist> Artist {  get; set; }
    public DbSet<Painting> Painting { get; set; }
}
