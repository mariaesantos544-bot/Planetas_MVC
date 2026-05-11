using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Planetas_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace Planetas_MVC.Contexts
{
    public class PlanetaDBContext : DbContext
    {
        
        public PlanetaDBContext(DbContextOptions<PlanetaDBContext> options) : base(options) {} //fazendo a conexão com o banco de dados

        public DbSet<Planeta> planeta{get; set;}
    }
}
