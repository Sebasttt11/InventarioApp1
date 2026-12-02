using PruebaInventario.ViewModels;

namespace PruebaInventario;

public partial class ReportesPage : ContentPage
{
    private ReportesViewModel ViewModel => (ReportesViewModel)BindingContext;

    public ReportesPage()
    {
        InitializeComponent();
        BindingContext = new ReportesViewModel();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ViewModel.CargarAsync();
    }
}
