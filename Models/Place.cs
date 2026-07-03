using CommunityToolkit.Mvvm.ComponentModel;

namespace MyFirstMauiApp.Models
{
    public class Place : ObservableObject
    {
        public string Name { get; set; }
        public string ShortInfo { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public string Image { get; set; }
        public string MapQuery { get; set; }

        private bool isFavorite;
        public bool IsFavorite
        {
            get => isFavorite;
            set
            {
                if (SetProperty(ref isFavorite, value))
                {
                    OnPropertyChanged(nameof(FavoriteIcon));
                }
            }
        }

        public string FavoriteIcon => IsFavorite ? "star.png" : "favorite.png";
    }
}
