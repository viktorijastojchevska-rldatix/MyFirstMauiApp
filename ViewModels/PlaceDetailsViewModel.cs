using MyFirstMauiApp.Constants;
using MyFirstMauiApp.Models;
using System.Windows.Input;

namespace MyFirstMauiApp.ViewModels
{
    public class PlaceDetailsViewModel : BaseViewModel
    {
        private Place selectedPlace;

        public Place SelectedPlace
        {
            get => selectedPlace;
            set => SetProperty(ref selectedPlace, value);
        }

        public ICommand OpenMapCommand { get; }
        public ICommand ToggleFavoriteCommand { get; }

        public PlaceDetailsViewModel(Dictionary<string, object> parameters)
        {
            ReadNavigationParameters(parameters);
            OpenMapCommand = new Command(async () => await OpenMapAsync());
            ToggleFavoriteCommand = new Command(ToggleFavorite);
        }

        private void ReadNavigationParameters(Dictionary<string, object> parameters)
        {
            if (parameters == null)
            {
                return;
            }

            if (parameters.TryGetValue(NavigationParameterKeys.SelectedPlace, out var selectedPlace) && selectedPlace is Place place)
            {
                SelectedPlace = place;
            }
        }

        private async Task OpenMapAsync()
        {
            if (SelectedPlace == null || string.IsNullOrWhiteSpace(SelectedPlace.MapQuery))
            {
                return;
            }

            var encodedLocation = Uri.EscapeDataString(SelectedPlace.MapQuery);
            var url = $"https://www.google.com/maps/search/?api=1&query={encodedLocation}";

            await Launcher.Default.OpenAsync(url);
        }

        private void ToggleFavorite()
        {
            if (SelectedPlace == null)
            {
                return;
            }

            SelectedPlace.IsFavorite = !SelectedPlace.IsFavorite;
        }
    }
}                       