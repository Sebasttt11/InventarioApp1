public abstract class ResumenInventario
{
    protected ResumenInventario(string categoria, string valor, int cantidad)
    {
        Categoria = categoria;
        Valor = valor;
        Cantidad = cantidad;
    }

    public string Categoria { get; }
    public string Valor { get; }
    public int Cantidad { get; }
    public abstract string Descripcion { get; }
}

public sealed class ResumenPorTipoEquipo : ResumenInventario
{
    public ResumenPorTipoEquipo(string tipo, int cantidad)
        : base("Equipos por tipo", tipo, cantidad)
    {
    }

    public override string Descripcion => $"{Valor}: {Cantidad} equipo(s)";
}

public sealed class ResumenPorResponsable : ResumenInventario
{
    public ResumenPorResponsable(string responsable, int cantidad)
        : base("Equipos por usuario registrador", responsable, cantidad)
    {
    }

    public override string Descripcion => $"{Valor}: {Cantidad} equipo(s) registrados";
}
