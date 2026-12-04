namespace workout_app.Pages;

public partial class DietInsertPage : ContentPage
{
    public DietInsertPage(DietInsertPageModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is DietInsertPageModel vm)
            await vm.OnAppearingAsync();
    }
}
