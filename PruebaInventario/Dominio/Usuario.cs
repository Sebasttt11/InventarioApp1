using System.Security.Cryptography;
using System.Text;

public abstract class Usuario : IExportable, IAutenticable
{
    private string _nombreUsuario = "";
    private string _passwordHash = "";
    public string PasswordHash => _passwordHash;
    public void CargarHash(string hash) => _passwordHash = hash;

    public string NombreUsuario
    {
        get => _nombreUsuario;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                throw new ArgumentException("El usuario debe tener al menos 3 caracteres");
            _nombreUsuario = value.Trim().ToLower();
        }
    }

    public void EstablecerPassword(string password)
    {
        if (password.Length < 8)
            throw new ArgumentException("La contraseña debe tener al menos 8 caracteres");
        _passwordHash = Hash(password);
    }

    public bool Autenticar(string password) => _passwordHash == Hash(password);

    public string ExportarCsv() => $"{NombreUsuario},{Rol}";

    public abstract string Rol { get; }
    public abstract bool PuedeEditar { get; }
    public abstract bool PuedeBorrar { get; }

    private static string Hash(string texto) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(texto)));
}

public class Administrador : Usuario
{
    public override string Rol => "Administrador";
    public override bool PuedeEditar => true;
    public override bool PuedeBorrar => true;
}

public class UsuarioLectura : Usuario
{
    public override string Rol => "Lectura";
    public override bool PuedeEditar => false;
    public override bool PuedeBorrar => false;
}
