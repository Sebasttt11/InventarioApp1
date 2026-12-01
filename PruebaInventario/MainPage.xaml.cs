using PruebaInventario.Data.Models;
using PruebaInventario.Dominio;
using Microsoft.EntityFrameworkCore;

namespace PruebaInventario;

public partial class MainPage : ContentPage
{
    public MainPage() => InitializeComponent();

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (Sesion.UsuarioActual == null)
        {
            await Shell.Current.GoToAsync("//login");
            return;
        }

        BtnAgregar.IsVisible = Sesion.UsuarioActual.PuedeEditar;
        // Title = $"Equipos - {Sesion.UsuarioActual.NombreUsuario} ({Sesion.UsuarioActual.Rol}) editar={Sesion.UsuarioActual.PuedeEditar}";

        try
        {
            using var db = new SistemaInventarioEscolarDbContext();
            var equipos = await db.Equipos
                .OrderBy(e => e.NumeroInventario)
                .ToListAsync();
            Lista.ItemsSource = equipos;
            LblEstado.Text = equipos.Count + " equipos";
        }
        catch (Exception ex)
        {
            LblEstado.Text = "Error de conexion";
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnAgregarClicked(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("agregar");

    private async void OnSalirClicked(object? sender, EventArgs e)
    {
        Sesion.UsuarioActual = null;
        await Shell.Current.GoToAsync("//login");
    }
}
