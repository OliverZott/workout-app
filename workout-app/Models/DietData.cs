namespace workout_app.Models;

// One entry per day: Timestamp is the day (midnight), Notes is free text about what was eaten
public class DietData : BaseEntity
{
    public string Notes { get; set; } = "";
    public DietRating Rating { get; set; }

    // For list display
    public string RatingText => Rating switch
    {
        DietRating.Ok => AppResources.diet_rating_ok,
        DietRating.Average => AppResources.diet_rating_average,
        _ => AppResources.diet_rating_bad
    };

    public bool HasNotes => !string.IsNullOrWhiteSpace(Notes);
}


public enum DietRating
{
    Ok,
    Average,
    Bad
}
