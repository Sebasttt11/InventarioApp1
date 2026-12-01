using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PruebaInventario.Modelos
{
    public class TipoEquipo
    {
        public int Id { get; set;}
        public string Nombre { get; set;} = string.Empty;
    }

    public class Equipo
    {
        public int Id {get; set;}
        public string NumeroInventario { get; set; } = string.Empty;
    public int TipoEquipoId { get; set; }
    public string? Marca { get; set; }          
    public string? Modelo { get; set; }
    public string? NumeroSerie { get; set; }
    public string? Departamento { get; set; }
    public string? Responsable { get; set; }
    public string? Ubicacion { get; set; }
    public string? Observaciones { get; set; }
    public string Estado { get; set; } = "Activo";
    public string? MotivoBaja { get; set; }
    public DateTime? FechaBaja { get; set; }
    public DateTime FechaRegistro { get; set; } = DateTime.Now;
    public int? RegistradoPorId { get; set; }
    public string? NombreTipoEquipo { get; set; }
    }
}