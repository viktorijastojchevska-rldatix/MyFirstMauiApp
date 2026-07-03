using MyFirstMauiApp.ViewModels;

namespace MyFirstMauiApp.Pages;

public partial class PlaceDetailsPage : ContentPage
{
    public PlaceDetailsPage(Dictionary<string, object> parameters)
    {
        InitializeComponent();
        BindingContext = new PlaceDetailsViewModel(parameters);
    }
}