using Microsoft.EntityFrameworkCore;

namespace Lojistik.API1.Models
{
    // Burası 'Controller' değil 'DbContext' olmalı
    public class LojistikContext : DbContext
    {
        public LojistikContext(DbContextOptions<LojistikContext> options) : base(options) { }

        // Veritabanındaki tablonuz
        public DbSet<Ilan> Ilanlar { get; set; }
    }
}