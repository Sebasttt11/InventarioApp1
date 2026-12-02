using PruebaInventario.ViewModels;

namespace PruebaInventario;

public partial class MainPage : ContentPage
{
    private EquiposViewModel ViewModel => (EquiposViewModel)BindingContext;

    public MainPage()
    {
        InitializeComponent();
        BindingContext = new EquiposViewModel();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ViewModel.CargarAsync();
    }
}
