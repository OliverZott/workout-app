using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Syncfusion.Maui.Toolkit.Charts;

namespace workout_app.PageModels;

public partial class OverviewPageModel : ObservableObject
{
    private readonly DatabaseService databaseService;
    private readonly ILogger<OverviewPageModel> logger;

    [ObservableProperty]
    private RangeType selectedRange = RangeType.Month;

    // Shared x-axis range, so the same date lines up in all charts
    [ObservableProperty]
    private DateTime from;

    [ObservableProperty]
    private DateTime to;

    [ObservableProperty]
    private double interval = 1;

    [ObservableProperty]
    private DateTimeIntervalType intervalType = DateTimeIntervalType.Days;

    // One entry per day with any activity (constant height, only whether the day was active matters)
    [ObservableProperty]
    private List<ActivityData> activeDays = [];

    // One column per rated day, split by rating so each series has its own color
    [ObservableProperty]
    private List<DietDayPoint> okDietDays = [];

    [ObservableProperty]
    private List<DietDayPoint> averageDietDays = [];

    [ObservableProperty]
    private List<DietDayPoint> badDietDays = [];

    [ObservableProperty]
    private List<WeightData> weights = [];

    [ObservableProperty]
    private List<BloodPressureData> bloodPressures = [];

    [ObservableProperty]
    private double? minWeightWithPadding;

    [ObservableProperty]
    private double? maxWeightWithPadding;

    [ObservableProperty]
    private double? minBloodPressureWithPadding;

    [ObservableProperty]
    private double? maxBloodPressureWithPadding;

    public OverviewPageModel(DatabaseService databaseService, ILogger<OverviewPageModel> logger)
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
            var from = SelectedRange switch
            {
                RangeType.Month    => today.AddMonths(-1).AddDays(1),
                // Starts on the 1st, so the monthly labels fall on the 1st
                RangeType.HalfYear => new DateTime(today.Year, today.Month, 1).AddMonths(-5),
                _                  => DateTime.MinValue
            };
            var to = today.AddDays(1);

            var activities = await databaseService.GetActivitiesAsync(from, to);
            var diet = await databaseService.GetDietAsync(from, to);
            var weights = await databaseService.GetWeightsAsync(from, to);
            var bloodPressures = await databaseService.GetCardioAsync(from, to);

            // "Max" spans from the earliest to the latest entry of any chart
            if (SelectedRange == RangeType.Max)
            {
                var timestamps = activities.Select(a => a.Timestamp)
                    .Concat(diet.Select(d => d.Timestamp))
                    .Concat(weights.Select(w => w.Timestamp))
                    .Concat(bloodPressures.Select(b => b.Timestamp))
                    .DefaultIfEmpty(today)
                    .ToList();
                // Whole months, so the monthly labels fall on the 1st
                var first = timestamps.Min();
                var last = timestamps.Max();
                from = new DateTime(first.Year, first.Month, 1);
                to = new DateTime(last.Year, last.Month, 1).AddMonths(1);
            }

            From = from;
            To = to;

            // Grid line / label interval: weekly for a month, otherwise monthly (max ~8 labels)
            if (SelectedRange == RangeType.Month)
            {
                IntervalType = DateTimeIntervalType.Days;
                Interval = 7;
            }
            else
            {
                var months = (to.Year - from.Year) * 12 + to.Month - from.Month;
                IntervalType = DateTimeIntervalType.Months;
                Interval = Math.Max(1, Math.Ceiling(months / 8.0));
            }

            // Placed at noon so each column is centered within its day
            ActiveDays = activities
                .Select(a => a.Timestamp.Date)
                .Distinct()
                .Select(day => new ActivityData { Timestamp = day.AddHours(12), Duration = 1 })
                .ToList();

            OkDietDays = DietDayPoint.ForRating(diet, DietRating.Ok);
            AverageDietDays = DietDayPoint.ForRating(diet, DietRating.Average);
            BadDietDays = DietDayPoint.ForRating(diet, DietRating.Bad);

            Weights = weights;
            // Rounded to the axis interval (1 kg / 20 mmHg), so the labels are whole steps
            MinWeightWithPadding = weights.Count > 0 ? Math.Floor(weights.Min(w => w.Weight) - 0.5) : null;
            MaxWeightWithPadding = weights.Count > 0 ? Math.Ceiling(weights.Max(w => w.Weight) + 0.5) : null;

            BloodPressures = bloodPressures;
            MinBloodPressureWithPadding = bloodPressures.Count > 0 ? Math.Floor((bloodPressures.Min(b => Math.Min(b.Diastolic, b.HeartRate)) - 5) / 20.0) * 20 : null;
            MaxBloodPressureWithPadding = bloodPressures.Count > 0 ? Math.Ceiling((bloodPressures.Max(b => Math.Max(b.Systolic, b.HeartRate)) + 5) / 20.0) * 20 : null;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Loading overview data failed");
        }
    }
}
