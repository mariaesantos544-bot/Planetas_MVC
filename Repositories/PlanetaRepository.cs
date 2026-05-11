using System.Collections.Generic;
using System.Linq;
using Planetas_MVC.Contexts;
using Planetas_MVC.Models;

namespace Planetas_MVC.Repositories
{
    public class PlanetaRepository
    {
        private readonly PlanetaDBContext _context;

        public PlanetaRepository(PlanetaDBContext context)
        {
            _context = context;
        }

        public List<Planeta> ObterPlanetas()
        {
            return _context.Planeta.ToList();
        }
    }
}