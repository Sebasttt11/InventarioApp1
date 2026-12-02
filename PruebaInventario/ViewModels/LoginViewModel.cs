using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using PruebaInventario.Data.Models;
using PruebaInventario.Dominio;

namespace PruebaInventario.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    [ObservableProperty]
    public partial string NombreUsuario { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Password { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Mensaje { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool EstaOcupado { get; set; }

    [RelayCommand]
    private async Task EntrarAsync()
    {
        if (EstaOcupado)
            return;

        if (string.IsNullOrWhiteSpace(NombreUsuario) || string.IsNullOrWhiteSpace(Password))
        {
            Mensaje = "Escribe usuario y contraseña.";
            return;
        }

        EstaOcupado = true;
        Mensaje = string.Empty;
        try
        {
            using var db = new SistemaInventarioEscolarDbContext();
            var fila = await db.Usuarios.FirstOrDefaultAsync(
                usuario => usuario.NombreUsuario == NombreUsuario.Trim().ToLower());

            if (fila == null)
            {
                Mensaje = "Usuario o contraseña incorrectos.";
                return;
            }

            var usuario = FabricaUsuarios.Crear(fila.Rol, fila.NombreUsuario, fila.PasswordHash);
            usuario.Id = fila.Id;
            if (!usuario.Autenticar(Password))
            {
                Mensaje = "Usuario o contraseña incorrectos.";
                return;
            }

            Sesion.UsuarioActual = usuario;
            Password = string.Empty;
            await Shell.Current.GoToAsync("//main");
        }
        catch (Exception ex)
        {
            Mensaje = $"No se pudo iniciar sesión: {ex.Message}";
        }
        finally
        {
            EstaOcupado = false;
        }
    }

    [RelayCommand]
    private Task AbrirRegistroAsync() => Shell.Current.GoToAsync("registro");
}
