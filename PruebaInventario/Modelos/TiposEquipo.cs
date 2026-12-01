using System;
using System.Collections.Generic;

namespace PruebaInventario.Data.Models;

public partial class TiposEquipo
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Equipos> Equipos { get; set; } = new List<Equipos>();
}
