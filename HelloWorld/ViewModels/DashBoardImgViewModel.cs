using HelloWorld.Models;
using System.Collections.ObjectModel;

namespace HelloWorld.ViewModels
{
    public class DashBoardImgViewModel
    {
        public ObservableCollection<Profile> Profiles { get; set; }
        public ObservableCollection<GenerateImage> GenerateImages { get; set; }

        public DashBoardImgViewModel()
        {
            LoadData();
        }
        private void LoadData()
        {
            Profiles = new ObservableCollection<Profile>()
            {
                new() {
                    Name = "Marco Rossi",
                    ProfileName = "dotnet_bot.png",
                    Nophotos = 5
                },
                new() {
                    Name = "Luca Bianchi",
                    ProfileName = "dotnet_bot.png",
                    Nophotos = 3
                },

                new() {
                    Name = "Giulia Verdi",
                    ProfileName = "dotnet_bot.png",
                    Nophotos = 8
                }
            };

            GenerateImages = new ObservableCollection<GenerateImage>()
            {
                 new() {
                    KeyWords = new List<string> { "nature", "mountains", "sunset" },
                    MainKeyWord = "nature",
                    ImagePath = "nature_mountains_sunset.jpg",
                 },

                new() {
                    KeyWords = new List<string> { "city", "night", "lights" },
                    MainKeyWord = "city",
                    ImagePath = "city_night_lights.jpg",
                },

                new() {
                    KeyWords = new List<string> { "ocean", "beach", "sunrise" },
                    MainKeyWord = "ocean",
                    ImagePath = "ocean_beach_sunrise.jpg",
                },

                new() {
                    KeyWords = new List<string> { "forest", "trees", "fog" },
                    MainKeyWord = "forest",
                    ImagePath = "forest_trees_fog.jpg",
                }
            };
        }
    }
}
