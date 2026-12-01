using PruebaInventario.Data.Models;
using PruebaInventario.Dominio;
using Microsoft.EntityFrameworkCore;

namespace PruebaInventario;

public partial class LoginPage : ContentPage
{
    public LoginPage() => InitializeComponent();

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Sesion.UsuarioActual = null;
        TxtPassword.Text = "";
        LblMensaje.Text = "";
    }

    private async void OnEntrarClicked(object? sender, EventArgs e)
    {
        string nombre = (TxtUsuario.Text ?? "").Trim().ToLower();
        string pass = TxtPassword.Text ?? "";

        if (nombre == "" || pass == "")
        {
            LblMensaje.Text = "Escribe usuario y contraseña.";
            return;
        }

        try
        {
            using var db = new SistemaInventarioEscolarDbContext();
            var fila = await db.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario == nombre);

            if (fila == null)
            {
                LblMensaje.Text = "Usuario o contraseña incorrectos.";
                return;
            }

            Usuario usuario = FabricaUsuarios.Crear(fila.Rol, fila.NombreUsuario, fila.PasswordHash);
            if (!usuario.Autenticar(pass))
            {
                LblMensaje.Text = "Usuario o contraseña incorrectos.";
                return;
            }

            Sesion.UsuarioActual = usuario;
            await Shell.Current.GoToAsync("//main");
        }
        catch (Exception ex)
        {
            LblMensaje.Text = "Error de conexion";
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnRegistroClicked(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("registro");
}
