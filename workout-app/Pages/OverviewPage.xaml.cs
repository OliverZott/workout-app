namespace workout_app.Pages;

public partial class OverviewPage : ContentPage
{
    private readonly OverviewPageModel viewModel;

    public OverviewPage(OverviewPageModel viewModel)
    {
        this.viewModel = viewModel;
        InitializeComponent();
        BindingContext = viewModel;
    }

    // Reload on every visit, entries may have changed on the other pages
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.LoadAsync();
    }
}
