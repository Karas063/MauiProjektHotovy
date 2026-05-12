namespace MauiProjekt;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnMenuClicked(object sender, EventArgs e)
    {
        // Toto programově vysune boční menu
        Shell.Current.FlyoutIsPresented = true;
    }
}