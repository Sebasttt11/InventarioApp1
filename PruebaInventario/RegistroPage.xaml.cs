using PruebaInventario.Data.Models;
using PruebaInventario.Dominio;
using Microsoft.EntityFrameworkCore;

namespace PruebaInventario;

public partial class RegistroPage : ContentPage
{
    public RegistroPage() => InitializeComponent();

    private void OnAdminToggled(object? sender, ToggledEventArgs e)
        => PanelAdmin.IsVisible = e.Value;

    private async void OnCrearClicked(object? sender, EventArgs e)
    {
        string nombre = (TxtUsuario.Text ?? "").Trim().ToLower();
        string pass = TxtPassword.Text ?? "";

        if (nombre == "" || pass == "")
        {
            LblMensaje.Text = "Llena usuario y contraseña.";
            return;
        }
        if (pass != (TxtConfirmar.Text ?? ""))
        {
            LblMensaje.Text = "Las contraseñas no coinciden.";
            return;
        }

        try
        {
            using var db = new SistemaInventarioEscolarDbContext();

            if (await db.Usuarios.AnyAsync(u => u.NombreUsuario == nombre))
            {
                LblMensaje.Text = "Ese usuario ya existe.";
                return;
            }

            // Si pide ser administrador, un administrador real debe autorizar
            if (SwAdmin.IsToggled)
            {
                string adminNombre = (TxtAdminUsuario.Text ?? "").Trim().ToLower();
                var admin = await db.Usuarios.FirstOrDefaultAsync(u =>
                    u.NombreUsuario == adminNombre && u.Rol == "Administrador");

                bool autorizado = admin != null &&
                    FabricaUsuarios.Crear(admin.Rol, admin.NombreUsuario, admin.PasswordHash)
                        .Autenticar(TxtAdminPassword.Text ?? "");

                if (!autorizado)
                {
                    LblMensaje.Text = "Autorización de administrador inválida.";
                    return;
                }
            }

            Usuario nuevo = SwAdmin.IsToggled ? new Administrador() : new UsuarioLectura();
            nuevo.NombreUsuario = nombre;      // valida: mínimo 3 caracteres
            nuevo.EstablecerPassword(pass);    // valida: mínimo 8 y la cifra

            db.Usuarios.Add(new Usuarios
            {
                NombreUsuario = nuevo.NombreUsuario,
                PasswordHash = nuevo.PasswordHash,
                Rol = nuevo.Rol
            });
            await db.SaveChangesAsync();

            await DisplayAlert("Listo", "Cuenta creada como " + nuevo.Rol + ".", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (ArgumentException ex)
        {
            LblMensaje.Text = ex.Message;      // el mensaje de tu clase Usuario
        }
        catch (Exception ex)
        {
            LblMensaje.Text = "Error de conexion";
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}