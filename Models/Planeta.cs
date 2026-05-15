using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Planetas_MVC.Models
{
   public class Planeta
   {
    public int Id { get; set;}

    [Required]
    public string Nome { get; set;}

    public string Descricao { get; set;}

    [Required]
    public decimal DistanciaSol { get; set;}

    [Required]
    public int QuantidadeLuas { get; set;}

    [Required]
    public int PossuiAneis { get; set;}

    public DateTime DataDescoberta { get; set;}

    public DateTime DataCadastro { get; set;}
   }
}