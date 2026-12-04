namespace workout_app.Models;

// One column of the diet day strip: constant height, only the color (the series) tells the rating
public class DietDayPoint
{
    public DateTime Timestamp { get; set; }
    public double Value { get; set; } = 1;

    // Placed at noon so each column is centered within its day
    public static List<DietDayPoint> ForRating(IEnumerable<DietData> entries, DietRating rating) =>
        entries
            .Where(e => e.Rating == rating)
            .Select(e => new DietDayPoint { Timestamp = e.Timestamp.Date.AddHours(12) })
            .ToList();
}
