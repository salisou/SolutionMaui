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
                    ProfileName = "image1",
                    Nophotos = 5
                },
                new() {
                    Name = "Luca Bianchi",
                    ProfileName = "image2.png",
                    Nophotos = 3
                },

                new() {
                    Name = "Giulia Verdi",
                    ProfileName = "image3.png",
                    Nophotos = 8
                },
                new() {
                    Name = "Francesca Neri",
                    ProfileName = "image4.png",
                    Nophotos = 2
                },
                new() {
                    Name = "Alessandro Russo",
                    ProfileName = "image5.png",
                    Nophotos = 6
                },
                new() {
                    Name = "Sofia Ferrari",
                    ProfileName = "image6.png",
                    Nophotos = 4
                },
            };

            GenerateImages = new ObservableCollection<GenerateImage>()
            {
                 new() {
                    KeyWords = new List<string> { "nature", "mountains", "sunset" },
                    MainKeyWord = "nature",
                    ImagePath = "image1",
                 },

                new() {
                    KeyWords = new List<string> { "city", "night", "lights" },
                    MainKeyWord = "city",
                    ImagePath = "image2",
                },

                new() {
                    KeyWords = new List<string> { "ocean", "beach", "sunrise" },
                    MainKeyWord = "ocean",
                    ImagePath = "image3",
                },

                new() {
                    KeyWords = new List<string> { "forest", "trees", "fog" },
                    MainKeyWord = "forest",
                    ImagePath = "image4",
                },
                new() {
                    KeyWords = new List<string> { "desert", "sand", "dunes" },
                    MainKeyWord = "desert",
                    ImagePath = "image5",
                }
            };
        }
    }
}
