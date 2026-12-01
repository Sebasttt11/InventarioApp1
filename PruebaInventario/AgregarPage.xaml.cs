using PruebaInventario.Data.Models;
using Microsoft.EntityFrameworkCore;
using PruebaInventario.Modelos;

namespace PruebaInventario;

public partial class AgregarPage : ContentPage
{
    private List<TiposEquipo> _tipos = new();

    public AgregarPage() => InitializeComponent();

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        using var db = new SistemaInventarioEscolarDbContext();
        _tipos = await db.TiposEquipo.OrderBy(t => t.Nombre).ToListAsync();
        PickerTipo.ItemsSource = _tipos.Select(t => t.Nombre).ToList();
    }

    private async void OnGuardarClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtInventario.Text) || PickerTipo.SelectedIndex < 0)
        {
            await DisplayAlert("Faltan datos", "Escribe el inventario y elige el tipo.", "OK");
            return;
        }

        using var db = new SistemaInventarioEscolarDbContext();

        string numero = TxtInventario.Text.Trim().ToUpper();
        if (await db.Equipos.AnyAsync(x => x.NumeroInventario == numero))
        {
            await DisplayAlert("Repetido", "Ese número de inventario ya existe.", "OK");
            return;
        }

        db.Equipos.Add(new Equipos
        {
            NumeroInventario = numero,
            TipoEquipoId = _tipos[PickerTipo.SelectedIndex].Id,
            Marca = TxtMarca.Text,
            Modelo = TxtModelo.Text,
            Departamento = TxtDepartamento.Text,
            Responsable = TxtResponsable.Text,
            Estado = "Activo"
        });
        await db.SaveChangesAsync();

        await DisplayAlert("Listo", "Equipo guardado.", "OK");
        await Shell.Current.GoToAsync("..");   // regresa a la lista
    }
}