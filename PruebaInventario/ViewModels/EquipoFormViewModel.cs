using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using PruebaInventario.Data.Models;
using PruebaInventario.Dominio;

namespace PruebaInventario.ViewModels;

public partial class EquipoFormViewModel : ObservableObject
{
    private int? _equipoId;
    private bool _inicializado;

    public ObservableCollection<TiposEquipo> TiposEquipo { get; } = new();

    [ObservableProperty]
    public partial string NumeroInventario { get; set; } = string.Empty;

    [ObservableProperty]
    public partial TiposEquipo? TipoSeleccionado { get; set; }

    [ObservableProperty]
    public partial string Marca { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Modelo { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string NumeroSerie { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Departamento { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Responsable { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Ubicacion { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Observaciones { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Estado { get; set; } = "Activo";

    [ObservableProperty]
    public partial string Mensaje { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Titulo { get; set; } = "Agregar equipo";

    [ObservableProperty]
    public partial bool EstaOcupado { get; set; }

    public async Task InicializarAsync(string? id)
    {
        if (_inicializado)
            return;

        _inicializado = true;
        if (Sesion.UsuarioActual?.PuedeEditar != true)
        {
            Mensaje = "Tu cuenta no puede modificar equipos.";
            await Shell.Current.GoToAsync("//main");
            return;
        }

        try
        {
            using var db = new SistemaInventarioEscolarDbContext();
            var tipos = await db.TiposEquipo.OrderBy(tipo => tipo.Nombre).ToListAsync();
            TiposEquipo.Clear();
            foreach (var tipo in tipos)
                TiposEquipo.Add(tipo);

            if (id == null)
                return;

            if (!int.TryParse(id, out var equipoId))
            {
                Mensaje = "El identificador del equipo no es válido.";
                await Shell.Current.GoToAsync("..");
                return;
            }

            var equipo = await db.Equipos.FindAsync(equipoId);
            if (equipo == null)
            {
                Mensaje = "El equipo ya no existe.";
                await Shell.Current.GoToAsync("..");
                return;
            }

            _equipoId = equipo.Id;
            Titulo = $"Editar equipo · {equipo.NumeroInventario}";
            NumeroInventario = equipo.NumeroInventario;
            TipoSeleccionado = TiposEquipo.FirstOrDefault(tipo => tipo.Id == equipo.TipoEquipoId);
            Marca = equipo.Marca ?? string.Empty;
            Modelo = equipo.Modelo ?? string.Empty;
            NumeroSerie = equipo.NumeroSerie ?? string.Empty;
            Departamento = equipo.Departamento ?? string.Empty;
            Responsable = equipo.Responsable ?? string.Empty;
            Ubicacion = equipo.Ubicacion ?? string.Empty;
            Observaciones = equipo.Observaciones ?? string.Empty;
            Estado = equipo.Estado;
        }
        catch (Exception ex)
        {
            Mensaje = $"No se pudo cargar el formulario: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task GuardarAsync()
    {
        if (Sesion.UsuarioActual?.PuedeEditar != true)
        {
            Mensaje = "Tu cuenta no puede modificar equipos.";
            return;
        }

        if (string.IsNullOrWhiteSpace(NumeroInventario) || TipoSeleccionado == null)
        {
            Mensaje = "Escribe el número de inventario y selecciona el tipo de equipo.";
            return;
        }

        var tipo = TipoSeleccionado;
        EstaOcupado = true;
        Mensaje = string.Empty;
        try
        {
            using var db = new SistemaInventarioEscolarDbContext();
            var numero = NumeroInventario.Trim().ToUpperInvariant();
            if (await db.Equipos.AnyAsync(equipo =>
                    equipo.NumeroInventario == numero && equipo.Id != (_equipoId ?? 0)))
            {
                Mensaje = "Ese número de inventario ya existe.";
                return;
            }

            var equipo = _equipoId.HasValue
                ? await db.Equipos.FindAsync(_equipoId.Value)
                : new Equipos();
            if (equipo == null)
            {
                Mensaje = "El equipo ya no existe.";
                await Shell.Current.GoToAsync("..");
                return;
            }

            equipo.NumeroInventario = numero;
            equipo.TipoEquipoId = tipo.Id;
            equipo.Marca = NuloSiVacio(Marca);
            equipo.Modelo = NuloSiVacio(Modelo);
            equipo.NumeroSerie = NuloSiVacio(NumeroSerie);
            equipo.Departamento = NuloSiVacio(Departamento);
            equipo.Responsable = NuloSiVacio(Responsable);
            equipo.Ubicacion = NuloSiVacio(Ubicacion);
            equipo.Observaciones = NuloSiVacio(Observaciones);
            equipo.Estado = string.IsNullOrWhiteSpace(Estado) ? "Activo" : Estado.Trim();

            if (!_equipoId.HasValue)
            {
                equipo.RegistradoPorId = Sesion.UsuarioActual.Id;
                db.Equipos.Add(equipo);
            }

            await db.SaveChangesAsync();
            await Shell.Current.DisplayAlertAsync(
                "Guardado",
                _equipoId.HasValue ? "El equipo se actualizó correctamente." : "El equipo se registró correctamente.",
                "Aceptar");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            Mensaje = $"No se pudo guardar el equipo: {ex.Message}";
        }
        finally
        {
            EstaOcupado = false;
        }
    }

    [RelayCommand]
    private Task CancelarAsync() => Shell.Current.GoToAsync("..");

    private static string? NuloSiVacio(string value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
