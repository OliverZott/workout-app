namespace workout_app.Pages;

public partial class DietChartPage : ContentPage
{
    // Typed access for bindings inside the list items (via x:Reference), which can't use RelativeSource safely on recycled rows
    public DietChartPageModel ViewModel { get; }

    public DietChartPage(DietChartPageModel viewModel)
    {
        ViewModel = viewModel;
        InitializeComponent();
        BindingContext = ViewModel;
    }

    // Reload on every visit, the entry may have been added or changed on the insert page
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ViewModel.LoadAsync();
    }
}
