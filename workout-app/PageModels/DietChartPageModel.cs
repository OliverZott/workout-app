using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace workout_app.PageModels;

public partial class DietChartPageModel : ObservableObject
{
    private readonly DatabaseService databaseService;
    private readonly ILogger<DietChartPageModel> logger;
    private List<DietData> entries = [];

    // First day of the month shown in the calendar
    private DateTime shownMonth = new(DateTime.Today.Year, DateTime.Today.Month, 1);

    // Rating per day, used to color the calendar cells
    [ObservableProperty]
    private IReadOnlyDictionary<DateTime, DietRating> ratings = new Dictionary<DateTime, DietRating>();

    // Number of days per rating in the shown month
    [ObservableProperty]
    private int okCount;

    [ObservableProperty]
    private int averageCount;

    [ObservableProperty]
    private int badCount;

    // Entries of the shown month, newest first
    [ObservableProperty]
    private ObservableCollection<DietData> visibleEntries = [];

    // Days after today can't be rated yet
    public DateTime Today => DateTime.Today;

    public DietChartPageModel(DatabaseService databaseService, ILogger<DietChartPageModel> logger)
    {
        this.databaseService = databaseService;
        this.logger = logger;
    }

    // All entries are loaded at once (one per day), so swiping to another month needs no reload
    public async Task LoadAsync()
    {
        try
        {
            entries = await databaseService.GetDietAsync(DateTime.MinValue, DateTime.MaxValue);
            UpdateRatings();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Loading diet data failed");
        }
    }

    // Called when the calendar is swiped to another month
    public void ShowMonth(DateTime month)
    {
        shownMonth = new DateTime(month.Year, month.Month, 1);
        UpdateMonth();
    }

    // Opens the entry of the tapped day, or an empty form if the day has none yet
    public async Task OpenDayAsync(DateTime day)
    {
        if (day.Date > DateTime.Today) return;

        await Shell.Current.GoToAsync(nameof(Pages.DietInsertPage), new Dictionary<string, object> { ["Date"] = day.Date });
    }

    private void UpdateRatings()
    {
        Ratings = entries
            .DistinctBy(e => e.Timestamp.Date)
            .ToDictionary(e => e.Timestamp.Date, e => e.Rating);
        UpdateMonth();
    }

    private void UpdateMonth()
    {
        var monthEntries = entries
            .Where(e => e.Timestamp.Year == shownMonth.Year && e.Timestamp.Month == shownMonth.Month)
            .ToList();

        OkCount = monthEntries.Count(e => e.Rating == DietRating.Ok);
        AverageCount = monthEntries.Count(e => e.Rating == DietRating.Average);
        BadCount = monthEntries.Count(e => e.Rating == DietRating.Bad);
        VisibleEntries = new ObservableCollection<DietData>(monthEntries.OrderByDescending(e => e.Timestamp));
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

        // Remove locally, then recolor the calendar and rebuild counters and list
        entries.Remove(entry);
        UpdateRatings();
    }

    [RelayCommand]
    public async Task GoToInsertDiet()
    {
        await Shell.Current.GoToAsync(nameof(Pages.DietInsertPage));
    }

    [RelayCommand]
    private Task EditDiet(DietData entry) => OpenDayAsync(entry.Timestamp);
}
