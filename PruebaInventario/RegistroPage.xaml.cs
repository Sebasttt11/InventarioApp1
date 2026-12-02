using PruebaInventario.Data.Models;
using PruebaInventario.Dominio;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace PruebaInventario;

public partial class RegistroPage : ContentPage
{
    private bool _primerUsuario;

    public RegistroPage() => InitializeComponent();

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            using var db = new SistemaInventarioEscolarDbContext();
            _primerUsuario = !await db.Usuarios.AnyAsync();
            SwAdmin.IsToggled = _primerUsuario;
            SwAdmin.IsEnabled = !_primerUsuario;
            LblPrimerUsuario.IsVisible = _primerUsuario;
            PanelAdmin.IsVisible = SwAdmin.IsToggled && !_primerUsuario;
        }
        catch (Exception ex)
        {
            LblMensaje.Text = $"No se pudo verificar el registro inicial: {ex.Message}";
        }
    }

    private void OnAdminToggled(object? sender, ToggledEventArgs e)
        => PanelAdmin.IsVisible = e.Value && !_primerUsuario;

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
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            if (await db.Usuarios.AnyAsync(u => u.NombreUsuario == nombre))
            {
                LblMensaje.Text = "Ese usuario ya existe.";
                return;
            }

            bool primerUsuario = !await db.Usuarios.AnyAsync();
            if (SwAdmin.IsToggled && !primerUsuario)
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

            Usuario nuevo = SwAdmin.IsToggled || primerUsuario
                ? new Administrador()
                : new UsuarioLectura();
            nuevo.NombreUsuario = nombre;      // valida: mínimo 3 caracteres
            nuevo.EstablecerPassword(pass);    // valida: mínimo 8 y la cifra

            db.Usuarios.Add(new Usuarios
            {
                NombreUsuario = nuevo.NombreUsuario,
                PasswordHash = nuevo.PasswordHash,
                Rol = nuevo.Rol
            });
            await db.SaveChangesAsync();
            await transaction.CommitAsync();

            await DisplayAlertAsync("Listo", "Cuenta creada como " + nuevo.Rol + ".", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (ArgumentException ex)
        {
            LblMensaje.Text = ex.Message;      // el mensaje de tu clase Usuario
        }
        catch (Exception ex)
        {
            LblMensaje.Text = "Error de conexion";
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }
}