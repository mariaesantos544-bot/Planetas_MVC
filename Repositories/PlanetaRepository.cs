using System.Collections.Generic;
using System.Linq;
using Planetas_MVC.Contexts;
using Planetas_MVC.Models;

namespace Planetas_MVC.Repositories
{
    public class PlanetaRepository
    {
        private readonly PlanetasDBContext _context;

        public PlanetaRepository(PlanetasDBContext context)
        {
            _context = context;
        }

        public List<Planeta> ObterPlanetas()
        {
            return _context.Planeta.ToList();
        }

        public void Adicionar(Planeta p)
        {
            _context.Planeta.Add(p);
            _context.SaveChanges();
    }

     public void Remover(int id)
        {
            var planeta = _context.Planeta.FirstOrDefault(p => p.Id == id);
        
        if (planeta == null) return;

        _context.Planeta.Remove(planeta);
        _context.SaveChanges();
        
        }
}

}