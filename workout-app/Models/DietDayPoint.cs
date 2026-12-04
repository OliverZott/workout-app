namespace workout_app.Models;

// One column of the diet day strip: constant height, only the color (the series) tells the rating
public class DietDayPoint
{
    public DateTime Timestamp { get; set; }
    public double Value { get; set; } = 1;
}
