using HelloWorld.ViewModels;

namespace HelloWorld.Pages;

public partial class DashboardImg : ContentPage
{
    public DashboardImg()
    {
        InitializeComponent();

        BindingContext = new DashBoardImgViewModel();
    }
}