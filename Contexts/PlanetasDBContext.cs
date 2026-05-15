using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Planetas_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace Planetas_MVC.Contexts
{
    public class PlanetasDBContext : DbContext
    {
        public PlanetasDBContext(DbContextOptions<PlanetasDBContext> options) : base(options)
        {
        }

        public DbSet<Planeta> Planeta{get; set; } 
    }
}