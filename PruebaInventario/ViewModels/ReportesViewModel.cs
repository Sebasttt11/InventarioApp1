using System.Collections.ObjectModel;
using System.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Microsoft.Maui.ApplicationModel;
using PruebaInventario.Data.Models;
using PruebaInventario.Dominio;

namespace PruebaInventario.ViewModels;

public partial class ReportesViewModel : ObservableObject
{
    private static readonly object EstadoCompartidoSync = new();
    private static int _pasosCompletados;
    private CancellationTokenSource? _cancelacion;

    public ObservableCollection<ResumenInventario> Resumenes { get; } = new();
    public ObservableCollection<string> Perfiles { get; } = new();

    [ObservableProperty]
    public partial double Progreso { get; set; }

    [ObservableProperty]
    public partial string TextoProgreso { get; set; } = "Listo para generar los reportes.";

    [ObservableProperty]
    public partial string Mensaje { get; set; } = string.Empty;

    [ObservableProperty]
    public partial int EquiposActivos { get; set; }

    [ObservableProperty]
    public partial int EquiposDelPrimerTipo { get; set; }

    [ObservableProperty]
    public partial string NombrePrimerTipo { get; set; } = "Sin tipos";

    [ObservableProperty]
    public partial bool EstaOcupado { get; set; }

    [RelayCommand]
    public async Task CargarAsync()
    {
        if (EstaOcupado)
            return;

        EstaOcupado = true;
        Mensaje = string.Empty;
        Progreso = 0;
        TextoProgreso = "Consultando tablas relacionadas...";
        _cancelacion = new CancellationTokenSource();
        var token = _cancelacion.Token;

        try
        {
            using var db = new SistemaInventarioEscolarDbContext();

            var porTipo = await (
                from equipo in db.Equipos.AsNoTracking()
                join tipo in db.TiposEquipo.AsNoTracking()
                    on equipo.TipoEquipoId equals tipo.Id
                group equipo by tipo.Nombre into grupo
                orderby grupo.Key
                select new { Nombre = grupo.Key, Total = grupo.Count() })
                .ToListAsync(token);

            var porUsuario = await (
                from equipo in db.Equipos.AsNoTracking()
                join usuario in db.Usuarios.AsNoTracking()
                    on equipo.RegistradoPorId equals (int?)usuario.Id
                group equipo by usuario.NombreUsuario into grupo
                orderby grupo.Key
                select new { Nombre = grupo.Key, Total = grupo.Count() })
                .ToListAsync(token);

            var equipos = await db.Equipos.AsNoTracking().ToListAsync(token);
            var tipos = await db.TiposEquipo.AsNoTracking().OrderBy(tipo => tipo.Id).ToListAsync(token);

            var coleccionEquipos = new ColeccionGenerica<Equipos>(equipos);
            EquiposActivos = coleccionEquipos
                .FiltrarPor(equipo => equipo.Estado, "Activo", StringComparer.OrdinalIgnoreCase)
                .Count();

            var primerTipo = tipos.FirstOrDefault();
            var tipoBuscado = primerTipo == null
                ? Array.Empty<TiposEquipo>()
                : new ColeccionGenerica<TiposEquipo>(tipos)
                    .FiltrarPor(tipo => tipo.Id, primerTipo.Id)
                    .ToArray();
            NombrePrimerTipo = tipoBuscado.FirstOrDefault()?.Nombre ?? "Sin tipos";
            EquiposDelPrimerTipo = primerTipo == null
                ? 0
                : coleccionEquipos.FiltrarPor(equipo => equipo.TipoEquipoId, primerTipo.Id).Count();

            Resumenes.Clear();
            foreach (var resumen in porTipo)
                Resumenes.Add(new ResumenPorTipoEquipo(resumen.Nombre, resumen.Total));
            foreach (var resumen in porUsuario)
                Resumenes.Add(new ResumenPorResponsable(resumen.Nombre, resumen.Total));

            if (Resumenes.Count == 0)
                Mensaje = "No hay datos relacionados para mostrar. Registra equipos y tipos para ver los JOIN.";

            CargarPerfilesPolimorficos();
            await PrepararResultadosAsync(token);
            TextoProgreso = "Reportes listos.";
        }
        catch (OperationCanceledException)
        {
            TextoProgreso = "Generación cancelada.";
        }
        catch (Exception ex)
        {
            Mensaje = $"No se pudieron generar los reportes: {ex.Message}";
            TextoProgreso = "No fue posible completar los reportes.";
        }
        finally
        {
            _cancelacion?.Dispose();
            _cancelacion = null;
            EstaOcupado = false;
        }
    }

    [RelayCommand]
    private void Cancelar()
    {
        _cancelacion?.Cancel();
    }

    [RelayCommand]
    private async Task VolverAsync() => await Shell.Current.GoToAsync("..");

    private void CargarPerfilesPolimorficos()
    {
        Usuario[] usuarios = { new Administrador(), new TecnicoInventario(), new UsuarioLectura() };
        Perfiles.Clear();
        foreach (var usuario in usuarios)
            Perfiles.Add(usuario.DescribirAcceso());
    }

    private async Task PrepararResultadosAsync(CancellationToken token)
    {
        const int pasos = 12;
        lock (EstadoCompartidoSync)
            _pasosCompletados = 0;

        IProgress<int> progresoReporte = new Progress<int>(valor =>
            MainThread.BeginInvokeOnMainThread(() =>
            {
                Progreso = (double)valor / pasos;
                TextoProgreso = $"Preparando visualización: {valor} de {pasos}";
            }));

        await Task.Run(async () =>
        {
            for (var paso = 0; paso < pasos; paso++)
            {
                token.ThrowIfCancellationRequested();
                await Task.Delay(100, token);

                int completados;
                lock (EstadoCompartidoSync)
                    completados = ++_pasosCompletados;

                progresoReporte.Report(completados);
            }
        }, token);
    }
}
