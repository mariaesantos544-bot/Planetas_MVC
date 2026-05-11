using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Planetas_MVC.Repositories;
using Planetas_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Planetas_MVC.Controllers
{

    public class PlanetaController : Controller
    {
        private readonly PlanetaRepository _repository;

        public PlanetaController(PlanetaRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            List<Planeta> planetas = _repository.ObterPlanetas();
            return View(planetas);
        }

    }
}