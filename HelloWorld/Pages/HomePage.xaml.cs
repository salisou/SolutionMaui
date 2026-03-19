namespace HelloWorld.Pages;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    private void visualizzaTascker_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new MyTasker());
    }

    private void visualizzaGestimImg_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new DashboardImg());
    }
}