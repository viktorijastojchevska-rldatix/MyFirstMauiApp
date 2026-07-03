using MyFirstMauiApp.ViewModels;

namespace MyFirstMauiApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new PlacesViewModel(Navigation);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is PlacesViewModel vm)
        {
            vm.UpdateFavorites();
        }
    }
}
