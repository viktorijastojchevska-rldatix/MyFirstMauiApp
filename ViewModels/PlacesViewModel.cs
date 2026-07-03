using CommunityToolkit.Mvvm.ComponentModel;
using MyFirstMauiApp.Constants;
using MyFirstMauiApp.Models;
using MyFirstMauiApp.Pages;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace MyFirstMauiApp.ViewModels
{
    public class PlacesViewModel : BaseViewModel
    {
        private readonly INavigation _navigation;
        public ObservableCollection<Place> Places { get; }
        public ObservableCollection<Place> FavoritePlaces { get; } = new();
        public bool HasFavorites => FavoritePlaces.Any();
        public bool IsFavoritesEmpty => !HasFavorites;
        public ICommand OpenPlaceCommand { get; }

        public PlacesViewModel(INavigation navigation)
        {
            _navigation = navigation;
            Places = CreatePlaces();
            OpenPlaceCommand = new Command<Place>(async place => await OpenPlaceAsync(place));
        }

        public void UpdateFavorites()
        {
            FavoritePlaces.Clear();

            foreach (var place in Places.Where(x => x.IsFavorite))
            {
                FavoritePlaces.Add(place);
            }

            OnPropertyChanged(nameof(HasFavorites));
            OnPropertyChanged(nameof(IsFavoritesEmpty));
        }

        private async Task OpenPlaceAsync(Place place)
        {
            if (place is null)
            {
                return;
            }

            var navigationParameters = new Dictionary<string, object>
            {
                { NavigationParameterKeys.SelectedPlace, place }
            };

            await _navigation.PushAsync(new PlaceDetailsPage(navigationParameters));
        }

        private ObservableCollection<Place> CreatePlaces()
        {
            return new ObservableCollection<Place>
            {
                new Place
                {
                    Name = "Stone Bridge",
                    ShortInfo = "One of the most recognizable symbols of Skopje.",
                    Description = "The Stone Bridge crosses the Vardar River and connects the modern city center with the historic Old Bazaar.",
                    Address = "Stone Bridge, Skopje",
                    Image = "stone_bridge.jpg",
                    MapQuery = "Stone Bridge Skopje"
                },
                new Place
                {
                    Name = "Kale Fortress",
                    ShortInfo = "Historic fortress with beautiful city views.",
                    Description = "Kale Fortress sits above the city and offers one of the best panoramic views of Skopje.",
                    Address = "Kale Fortress, Skopje",
                    Image = "kale_fortress.jpg",
                    MapQuery = "Kale Fortress Skopje"
                },
                new Place
                {
                    Name = "Old Bazaar",
                    ShortInfo = "The oldest marketplace in Skopje.",
                    Description = "The Old Bazaar is filled with shops, cafes, restaurants and historical buildings.",
                    Address = "Old Bazaar, Skopje",
                    Image = "old_bazaar.jpg",
                    MapQuery = "Old Bazaar Skopje"
                },
                new Place
                {
                    Name = "Macedonia Square",
                    ShortInfo = "The central square of Skopje.",
                    Description = "Macedonia Square is the heart of the city and a popular gathering place for locals and tourists.",
                    Address = "Macedonia Square, Skopje",
                    Image = "macedonia_square.jpg",
                    MapQuery = "Macedonia Square Skopje"
                },
                new Place
                {
                    Name = "Mother Teresa Memorial House",
                    ShortInfo = "Dedicated to the life of Mother Teresa.",
                    Description = "A memorial museum honoring Mother Teresa, who was born in Skopje.",
                    Address = "Macedonia Street, Skopje",
                    Image = "mother_teresa.jpg",
                    MapQuery = "Mother Teresa Memorial House Skopje"
                },
                new Place
                {
                    Name = "Matka Canyon",
                    ShortInfo = "One of the most beautiful natural attractions near Skopje.",
                    Description = "Matka Canyon offers hiking, kayaking, caves and spectacular views.",
                    Address = "Matka Canyon, Skopje",
                    Image = "matka_canyon.jpg",
                    MapQuery = "Matka Canyon Skopje"
                }
            };
        }
    }
}

