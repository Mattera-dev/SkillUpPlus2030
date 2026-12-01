using aula.Shared;

namespace aula.Features.About;

public partial class ProjectAboutPage : ContentPage
{
    public ProjectAboutPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _ = MotionEffects.AnimatePageAsync(Content);
    }

    private async void OnBackClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//app/dashboard");
}
