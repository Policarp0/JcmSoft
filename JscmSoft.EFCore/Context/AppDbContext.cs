using JcmSoft.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JscmSoft.EFCore.Context
{
    public class AppDbContext : DbContext
    {

        public DbSet<Departamento> departamentos {  get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(AppConfig.GetConnectionString());
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Departamento>()
                .Property(e => e.Descricao)
                .HasMaxLength(200)
                .HasColumnName("descricao");
        }
    } 
}
