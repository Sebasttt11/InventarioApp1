using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using PruebaInventario.Data.Models;
using PruebaInventario.Dominio;

namespace PruebaInventario.ViewModels;

public partial class EquiposViewModel : ObservableObject
{
    private List<Equipos> _todos = new();
    private bool _cargaEnCurso;

    public ObservableCollection<Equipos> Equipos { get; } = new();

    [ObservableProperty]
    public partial string Buscar { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Mensaje { get; set; } = string.Empty;

    [ObservableProperty]
    public partial int TotalEquipos { get; set; }

    [ObservableProperty]
    public partial int EquiposActivos { get; set; }

    [ObservableProperty]
    public partial bool EstaOcupado { get; set; }

    [ObservableProperty]
    public partial string UsuarioActual { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool PuedeEditar { get; set; }

    partial void OnBuscarChanged(string value) => AplicarFiltro();

    [RelayCommand]
    public async Task CargarAsync()
    {
        if (Sesion.UsuarioActual == null)
        {
            await Shell.Current.GoToAsync("//login");
            return;
        }

        if (_cargaEnCurso)
            return;

        UsuarioActual = Sesion.UsuarioActual.NombreUsuario;
        PuedeEditar = Sesion.UsuarioActual.PuedeEditar;
        _cargaEnCurso = true;
        EstaOcupado = true;
        Mensaje = string.Empty;
        try
        {
            using var db = new SistemaInventarioEscolarDbContext();
            _todos = await db.Equipos
                .Include(equipo => equipo.TipoEquipo)
                .OrderBy(equipo => equipo.NumeroInventario)
                .ToListAsync();

            foreach (var equipo in _todos)
            {
                equipo.PuedeEditar = Sesion.UsuarioActual.PuedeEditar;
                equipo.PuedeBorrar = Sesion.UsuarioActual.PuedeBorrar;
            }

            TotalEquipos = _todos.Count;
            EquiposActivos = _todos.Count(equipo =>
                string.Equals(equipo.Estado, "Activo", StringComparison.OrdinalIgnoreCase));
            AplicarFiltro();
        }
        catch (Exception ex)
        {
            Mensaje = $"No se pudieron cargar los equipos: {ex.Message}";
        }
        finally
        {
            _cargaEnCurso = false;
            EstaOcupado = false;
        }
    }

    [RelayCommand]
    private async Task AgregarAsync()
    {
        if (Sesion.UsuarioActual?.PuedeEditar != true)
        {
            Mensaje = "Tu cuenta no puede agregar equipos.";
            return;
        }

        await Shell.Current.GoToAsync("agregar");
    }

    [RelayCommand]
    private async Task EditarAsync(Equipos? equipo)
    {
        if (Sesion.UsuarioActual?.PuedeEditar != true)
        {
            Mensaje = "Tu cuenta no puede editar equipos.";
            return;
        }

        if (equipo == null)
        {
            Mensaje = "No se pudo identificar el equipo seleccionado.";
            return;
        }

        await Shell.Current.GoToAsync($"agregar?id={equipo.Id}");
    }

    [RelayCommand]
    private async Task EliminarAsync(Equipos? equipo)
    {
        if (Sesion.UsuarioActual?.PuedeBorrar != true)
        {
            Mensaje = "Tu cuenta no puede eliminar equipos.";
            return;
        }

        if (equipo == null)
        {
            Mensaje = "No se pudo identificar el equipo seleccionado.";
            return;
        }

        bool confirmar = await Shell.Current.DisplayAlertAsync(
            "Eliminar equipo",
            $"¿Quieres eliminar el equipo {equipo.NumeroInventario}? Esta acción no se puede deshacer.",
            "Eliminar",
            "Cancelar");
        if (!confirmar)
            return;

        EstaOcupado = true;
        try
        {
            using var db = new SistemaInventarioEscolarDbContext();
            var equipoDb = await db.Equipos.FindAsync(equipo.Id);
            if (equipoDb == null)
            {
                Mensaje = "El equipo ya fue eliminado.";
                EstaOcupado = false;
                await CargarAsync();
                return;
            }

            db.Equipos.Remove(equipoDb);
            await db.SaveChangesAsync();
            Mensaje = "Equipo eliminado correctamente.";
            EstaOcupado = false;
            await CargarAsync();
        }
        catch (Exception ex)
        {
            Mensaje = $"No se pudo eliminar el equipo: {ex.Message}";
        }
        finally
        {
            EstaOcupado = false;
        }
    }

    [RelayCommand]
    private Task AbrirReportesAsync() => Shell.Current.GoToAsync("reportes");

    [RelayCommand]
    private async Task CerrarSesionAsync()
    {
        Sesion.UsuarioActual = null;
        await Shell.Current.GoToAsync("//login");
    }

    private void AplicarFiltro()
    {
        var filtro = Buscar.Trim();
        var resultado = string.IsNullOrEmpty(filtro)
            ? _todos
            : _todos.Where(equipo =>
                equipo.NumeroInventario.Contains(filtro, StringComparison.OrdinalIgnoreCase)
                || (equipo.Marca?.Contains(filtro, StringComparison.OrdinalIgnoreCase) ?? false)
                || (equipo.Modelo?.Contains(filtro, StringComparison.OrdinalIgnoreCase) ?? false)
                || (equipo.TipoEquipo?.Nombre.Contains(filtro, StringComparison.OrdinalIgnoreCase) ?? false))
                .ToList();

        Equipos.Clear();
        foreach (var equipo in resultado)
            Equipos.Add(equipo);
    }
}
