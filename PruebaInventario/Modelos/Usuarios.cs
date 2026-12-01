using System;
using System.Collections.Generic;

namespace PruebaInventario.Data.Models;

public partial class Usuarios
{
    public int Id { get; set; }

    public string NombreUsuario { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Rol { get; set; } = null!;

    public virtual ICollection<Equipos> Equipos { get; set; } = new List<Equipos>();
}
