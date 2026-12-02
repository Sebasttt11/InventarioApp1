namespace PruebaInventario;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("agregar", typeof(AgregarPage));
        Routing.RegisterRoute("registro", typeof(RegistroPage));
        Routing.RegisterRoute("reportes", typeof(ReportesPage));
    }
}
