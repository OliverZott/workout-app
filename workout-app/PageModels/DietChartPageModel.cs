using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Syncfusion.Maui.Toolkit.Charts;
using System.Collections.ObjectModel;

namespace workout_app.PageModels;

public partial class DietChartPageModel : ObservableObject
{
    private readonly DatabaseService databaseService;
    private readonly ILogger<DietChartPageModel> logger;
    private List<DietData> entries = [];

    [ObservableProperty]
    private RangeType selectedRange = RangeType.Week;

    // x-axis range of the day strip
    [ObservableProperty]
    private DateTime from;

    [ObservableProperty]
    private DateTime to;

    [ObservableProperty]
    private double interval = 1;

    [ObservableProperty]
    private DateTimeIntervalType intervalType = DateTimeIntervalType.Days;

    // One column per rated day; the rating decides which series (and so which color) the day belongs to
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(OkCount))]
    private List<DietDayPoint> okDays = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AverageCount))]
    private List<DietDayPoint> averageDays = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BadCount))]
    private List<DietDayPoint> badDays = [];

    public int OkCount => OkDays.Count;
    public int AverageCount => AverageDays.Count;
    public int BadCount => BadDays.Count;

    // Entry list below the chart, newest first
    [ObservableProperty]
    private ObservableCollection<DietData> visibleEntries = [];

    public DietChartPageModel(DatabaseService databaseService, ILogger<DietChartPageModel> logger)
    {
        this.databaseService = databaseService;
        this.logger = logger;
    }

    partial void OnSelectedRangeChanged(RangeType value) => _ = LoadAsync();

    [RelayCommand]
    private void SelectRange(string range)
    {
        if (Enum.TryParse(range, out RangeType selected))
            SelectedRange = selected;
    }

    public async Task LoadAsync()
    {
        try
        {
            var today = DateTime.Today;
            var rangeFrom = SelectedRange switch
            {
                RangeType.Week  => today.AddDays(-6),
                RangeType.Month => today.AddMonths(-1).AddDays(1),
                // Starts on the 1st, so the monthly labels fall on the 1st
                _               => new DateTime(today.Year, today.Month, 1).AddMonths(-5)
            };
            var rangeTo = today.AddDays(1);

            var loaded = await databaseService.GetDietAsync(rangeFrom, rangeTo);

            From = rangeFrom;
            To = rangeTo;

            // Grid line / label interval: daily for a week, weekly for a month, monthly for half a year
            (IntervalType, Interval) = SelectedRange switch
            {
                RangeType.Week  => (DateTimeIntervalType.Days, 1d),
                RangeType.Month => (DateTimeIntervalType.Days, 7d),
                _               => (DateTimeIntervalType.Months, 1d)
            };

            entries = loaded;
            UpdateChart();
            VisibleEntries = new ObservableCollection<DietData>(entries.OrderByDescending(e => e.Timestamp));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Loading diet data failed");
        }
    }

    // Placed at noon so each column is centered within its day
    private List<DietDayPoint> ToDayPoints(DietRating rating) =>
        entries
            .Where(e => e.Rating == rating)
            .Select(e => new DietDayPoint { Timestamp = e.Timestamp.Date.AddHours(12) })
            .ToList();

    private void UpdateChart()
    {
        OkDays = ToDayPoints(DietRating.Ok);
        AverageDays = ToDayPoints(DietRating.Average);
        BadDays = ToDayPoints(DietRating.Bad);
    }

    [RelayCommand]
    private async Task DeleteDiet(DietData entry)
    {
        var confirm = await Shell.Current.DisplayAlertAsync(
            AppResources.displayalert_want_to_delete, $"{entry.Timestamp:dd.MM.yyyy}\n{entry.RatingText}",
            AppResources.button_yes, AppResources.button_no);

        if (!confirm) return;

        try
        {
            await databaseService.DeleteAsync(entry);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Deleting diet entry failed");
            await Shell.Current.DisplayAlertAsync(AppResources.displayalert_delete_failed, AppResources.displayalert_error_message, AppResources.button_ok);
            return;
        }

        // Remove locally so the list keeps its scroll position, then rebuild the chart
        entries.Remove(entry);
        VisibleEntries.Remove(entry);
        UpdateChart();
    }

    [RelayCommand]
    public async Task GoToInsertDiet()
    {
        await Shell.Current.GoToAsync(nameof(Pages.DietInsertPage));
    }

    [RelayCommand]
    private async Task EditDiet(DietData entry)
    {
        await Shell.Current.GoToAsync(nameof(Pages.DietInsertPage), new Dictionary<string, object> { ["Entry"] = entry });
    }
}
