using PruebaInventario.ViewModels;

namespace PruebaInventario;

[QueryProperty(nameof(EquipoId), "id")]
public partial class AgregarPage : ContentPage
{
    private EquipoFormViewModel ViewModel => (EquipoFormViewModel)BindingContext;

    public string? EquipoId { get; set; }

    public AgregarPage()
    {
        InitializeComponent();
        BindingContext = new EquipoFormViewModel();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ViewModel.InicializarAsync(EquipoId);
    }
}
