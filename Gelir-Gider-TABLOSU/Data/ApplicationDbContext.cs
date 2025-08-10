using Microsoft.EntityFrameworkCore;
using GelirTablosuProjesi.Models;
using System.Collections.Generic;

namespace GelirTablosuProjesi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Gelir> Gelirler { get; set; }
    }
}
