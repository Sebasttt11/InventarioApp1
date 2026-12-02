namespace PruebaInventario.Dominio;

// Guarda quién inició sesión mientras la app está abierta
public static class Sesion
{
    public static Usuario? UsuarioActual { get; set; }
}

// Convierte una fila de la base en el objeto correcto (polimorfismo)
public static class FabricaUsuarios
{
    public static Usuario Crear(string rol, string nombre, string hash)
    {
        Usuario u = rol switch
        {
            "Administrador" => new Administrador(),
            "Tecnico" => new TecnicoInventario(),
            "Lectura" => new UsuarioLectura(),
            _ => throw new ArgumentException($"El rol '{rol}' no está reconocido.", nameof(rol))
        };
        u.NombreUsuario = nombre;
        u.CargarHash(hash);
        return u;
    }
}