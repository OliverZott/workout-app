using Syncfusion.Maui.Toolkit.Calendar;

namespace workout_app.Pages.Controls;

// Picks the diet calendar cell template by the rating of the cell's day
public class DietCalendarCellTemplateSelector : DataTemplateSelector
{
    public DataTemplate? OkTemplate { get; set; }
    public DataTemplate? AverageTemplate { get; set; }
    public DataTemplate? BadTemplate { get; set; }
    public DataTemplate? EmptyTemplate { get; set; }

    // Set by the page whenever the entries change; the calendar has to be redrawn afterwards
    public IReadOnlyDictionary<DateTime, DietRating> Ratings { get; set; } = new Dictionary<DateTime, DietRating>();

    protected override DataTemplate? OnSelectTemplate(object item, BindableObject container)
    {
        if (item is not CalendarCellDetails cell || !Ratings.TryGetValue(cell.Date.Date, out var rating))
            return EmptyTemplate;

        return rating switch
        {
            DietRating.Ok => OkTemplate,
            DietRating.Average => AverageTemplate,
            _ => BadTemplate
        };
    }
}
