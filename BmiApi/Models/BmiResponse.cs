namespace BmiApi.Models;

public class BmiResponse
{
    public double Bmi { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Recommendation { get; set; } = string.Empty;
    public List<MealSuggestion> MealSuggestions { get; set; } = new();
    public List<WeeklyPlanDay> WeeklyPlan { get; set; } = new();
}

public class MealSuggestion
{
    public string Emoji { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
}

public class WeeklyPlanDay
{
    public string Day { get; set; } = string.Empty;
    public string Emoji { get; set; } = string.Empty;
    public string Activity { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public string Focus { get; set; } = string.Empty;
}
