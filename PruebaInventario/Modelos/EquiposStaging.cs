using System;
using System.Collections.Generic;

namespace PruebaInventario.Data.Models;

public partial class EquiposStaging
{
    public byte Id { get; set; }

    public string Departamento { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Equipo { get; set; }

    public string? Marca { get; set; }

    public string? Modelo { get; set; }

    public string? NumeroSerie { get; set; }

    public string? NumeroInventario { get; set; }

    public string? Ubicacion { get; set; }

    public string Estado { get; set; } = null!;

    public string? FechaBaja { get; set; }

    public string? MotivoBaja { get; set; }

    public DateTime FechaRegistro { get; set; }

    public string? Revisar { get; set; }

    public string? Revisar2 { get; set; }

    public string? Observaciones { get; set; }
}
