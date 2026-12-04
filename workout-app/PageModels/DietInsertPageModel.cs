using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.ComponentModel;

namespace workout_app.PageModels;

public partial class DietInsertPageModel : ObservableObject, IQueryAttributable
{
    private readonly DatabaseService databaseService;
    private readonly ILogger<DietInsertPageModel> logger;

    // The entry already saved for the selected day; saving then updates it instead of adding a second one
    private DietData? existingEntry;
    private bool initialLoadDone;

    public DateTimePickerModel DateTimePicker { get; } = new();

    [ObservableProperty]
    private DietRating? selectedRating;

    [ObservableProperty]
    private string notes = "";

    public DietInsertPageModel(DatabaseService databaseService, ILogger<DietInsertPageModel> logger)
    {
        this.databaseService = databaseService;
        this.logger = logger;
        DateTimePicker.PropertyChanged += OnDateTimePickerChanged;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("Entry", out var value) || value is not DietData entry) return;

        // Changing the date loads the entry of that day
        DateTimePicker.SelectedDate = entry.Timestamp.Date;
    }

    public async Task OnAppearingAsync()
    {
        if (initialLoadDone) return;

        initialLoadDone = true;
        await LoadDayAsync();
    }

    private void OnDateTimePickerChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(DateTimePickerModel.SelectedDate))
            _ = LoadDayAsync();
    }

    // Shows what was saved for the selected day, or an empty form if there is nothing yet
    private async Task LoadDayAsync()
    {
        var day = DateTimePicker.SelectedDate.Date;

        try
        {
            var entry = await databaseService.GetDietForDayAsync(day);

            // The date was changed again while loading
            if (day != DateTimePicker.SelectedDate.Date) return;

            existingEntry = entry;
            SelectedRating = entry?.Rating;
            Notes = entry?.Notes ?? "";
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Loading diet entry failed");
        }
    }

    [RelayCommand]
    private void SelectRating(DietRating rating) => SelectedRating = rating;

    [RelayCommand]
    private async Task SaveDiet()
    {
        if (SelectedRating == null) return;

        var entry = new DietData
        {
            Id = existingEntry?.Id ?? 0,
            Timestamp = DateTimePicker.SelectedDate.Date,
            Rating = SelectedRating.Value,
            Notes = Notes ?? ""
        };

        var alertMessage = $"{entry.Timestamp:dd.MM.yyyy}\n{AppResources.diet_rating}: {entry.RatingText}";
        var confirm = await Shell.Current.DisplayAlertAsync(AppResources.displayalert_want_to_save, alertMessage, AppResources.button_yes, AppResources.button_no);

        if (!confirm) return;

        try
        {
            if (existingEntry != null)
                await databaseService.UpdateAsync(entry);
            else
                await databaseService.AddDietAsync(entry);
        }
        catch (Exception ex)
        {
            // Stay on the page so the input is not lost
            logger.LogError(ex, "Saving diet entry failed");
            await Shell.Current.DisplayAlertAsync(AppResources.displayalert_save_failed, AppResources.displayalert_error_message, AppResources.button_ok);
            return;
        }

        await Shell.Current.GoToAsync("..");
    }
}
