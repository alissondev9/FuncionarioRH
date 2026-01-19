using FuncionarioRH.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FuncionarioRH.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Funcionario> Funcionarios { get; set; }
    }
}
