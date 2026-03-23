using Microsoft.EntityFrameworkCore;
using PracticaMvcCore2AGM.Models;

namespace PracticaMvcCore2AGM.Data
{
    public class LibrosContext : DbContext
    {
        public LibrosContext(DbContextOptions<LibrosContext> options) : base(options)
        {

        }

        public DbSet<Libros> Libros { get; set; }
        public DbSet<Generos> Generos { get; set; }
        public DbSet<Pedido> Pedido { get; set; }
        public DbSet<VistaPedidos> VistaPedidos { get; set; }
        public DbSet<Usuarios> Usuarios { get; set; }
    }
}
