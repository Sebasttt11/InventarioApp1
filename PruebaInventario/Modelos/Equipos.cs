using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaInventario.Data.Models;

public partial class Equipos
{
    public int Id { get; set; }

    public string NumeroInventario { get; set; } = null!;

    public int TipoEquipoId { get; set; }

    public string? Marca { get; set; }

    public string? Modelo { get; set; }

    public string? NumeroSerie { get; set; }

    public string? Departamento { get; set; }

    public string? Responsable { get; set; }

    public string? Ubicacion { get; set; }

    public string? Observaciones { get; set; }

    public string Estado { get; set; } = null!;

    public string? MotivoBaja { get; set; }

    public DateTime? FechaBaja { get; set; }

    public DateTime FechaRegistro { get; set; }

    public int? RegistradoPorId { get; set; }

    public virtual Usuarios? RegistradoPor { get; set; }

    public virtual TiposEquipo TipoEquipo { get; set; } = null!;
    
     [NotMapped]
    public bool PuedeEditar { get; set; } = false;

    [NotMapped]
    public bool PuedeBorrar { get; set; } = false;
}
