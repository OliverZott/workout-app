using Syncfusion.Maui.Toolkit.Calendar;
using System.ComponentModel;
using workout_app.Pages.Controls;

namespace workout_app.Pages;

public partial class DietChartPage : ContentPage
{
    private readonly DietCalendarCellTemplateSelector cellSelector;

    // Typed access for bindings inside the list items (via x:Reference), which can't use RelativeSource safely on recycled rows
    public DietChartPageModel ViewModel { get; }

    public DietChartPage(DietChartPageModel viewModel)
    {
        ViewModel = viewModel;
        InitializeComponent();
        BindingContext = ViewModel;

        cellSelector = (DietCalendarCellTemplateSelector)Resources["DietCellSelector"];
        ViewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    // Reload on every visit, the entry may have been added or changed on the insert page
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ViewModel.LoadAsync();
    }

    // The calendar has no binding for the cell colors: hand over the new ratings and redraw by setting the template again
    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(DietChartPageModel.Ratings)) return;

        cellSelector.Ratings = ViewModel.Ratings;
        Calendar.MonthView.CellTemplate = null;
        Calendar.MonthView.CellTemplate = cellSelector;
    }

    private async void OnCalendarTapped(object? sender, CalendarTappedEventArgs e)
    {
        if (e.Element == CalendarElement.CalendarCell)
            await ViewModel.OpenDayAsync(e.Date);
    }

    // The month view always spans 6 weeks starting with the week of the 1st, so the middle date lies in the shown month
    private void OnCalendarViewChanged(object? sender, CalendarViewChangedEventArgs e)
    {
        if (e.NewVisibleDates.Count > 0)
            ViewModel.ShowMonth(e.NewVisibleDates[e.NewVisibleDates.Count / 2]);
    }
}
