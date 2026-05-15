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
            ViewBag.TotalPlanetas = planetas.Count;
            return View(planetas);
        }

         public IActionResult Cadastro()
        {
            ViewData["Title"] = "Cadastro";
            return View();
        }

        [HttpPost]
        public IActionResult Cadastro(Planeta p)

        {
            string DistanciaSolString = Request.Form["DistanciaSol"].ToString().Replace(".",",");

            if (decimal.TryParse(DistanciaSolString, out var DistanciaSolConvertida))
            {
                p.DistanciaSol = DistanciaSolConvertida;
            }

            _repository.Adicionar(p);

            return RedirectToAction("Index");

        }

         [HttpPost]

        public IActionResult Deletar(int id)
        {
            _repository.Remover(id);
            return RedirectToAction("Index");
        }

    }
}