using BmiApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BmiApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BmiController : ControllerBase
{
    [HttpPost]
    public ActionResult<BmiResponse> Calculate([FromBody] BmiRequest request)
    {
        if (request.Height <= 0 || request.Weight <= 0)
            return BadRequest(new { error = "Height and weight must be positive numbers." });

        if (request.Age < 1 || request.Age > 120)
            return BadRequest(new { error = "Age must be between 1 and 120." });

        double bmi = request.Weight / (request.Height * request.Height);
        bmi = Math.Round(bmi, 2);

        string category = bmi switch
        {
            < 18.5 => "Underweight",
            < 25.0 => "Normal",
            < 30.0 => "Overweight",
            _      => "Obese"
        };

        string recommendation = BuildRecommendation(category, request.Gender, request.ActivityLevel, request.Age);
        var meals = GetMealSuggestions(category);
        var weeklyPlan = BuildWeeklyPlan(category, request.ActivityLevel);

        return Ok(new BmiResponse
        {
            Bmi = bmi,
            Category = category,
            Recommendation = recommendation,
            MealSuggestions = meals,
            WeeklyPlan = weeklyPlan
        });
    }

    private static List<WeeklyPlanDay> BuildWeeklyPlan(string category, string activityLevel)
    {
        int intensity = activityLevel.ToLower() switch
        {
            "sedentary"         => 0,
            "lightly_active"    => 1,
            "moderately_active" => 2,
            "very_active"       => 3,
            "extra_active"      => 4,
            _                   => 1
        };

        (string cardio, string cardioDur) = intensity switch
        {
            0 => ("Light Walk",         "20 mins"),
            1 => ("Brisk Walk / Jog",   "25 mins"),
            2 => ("Cardio Session",     "30 mins"),
            3 => ("HIIT Cardio",        "35 mins"),
            _ => ("Intense Cardio",     "45 mins")
        };

        (string strength, string strengthDur) = intensity switch
        {
            0 => ("Bodyweight Basics",  "15 mins"),
            1 => ("Full Body Strength", "25 mins"),
            2 => ("Strength Training",  "35 mins"),
            3 => ("Heavy Lifting",      "45 mins"),
            _ => ("Power Lifting",      "60 mins")
        };

        return category switch
        {
            "Underweight" => new List<WeeklyPlanDay>
            {
                new() { Day = "Day 1", Emoji = "💪", Activity = strength,     Duration = strengthDur, Focus = "Upper body — build mass" },
                new() { Day = "Day 2", Emoji = "🚶", Activity = "Light Walk",  Duration = "20 mins",   Focus = "Active recovery" },
                new() { Day = "Day 3", Emoji = "🏋️", Activity = strength,     Duration = strengthDur, Focus = "Lower body — squats & deadlifts" },
                new() { Day = "Day 4", Emoji = "😴", Activity = "Rest",        Duration = "—",         Focus = "Full recovery + eat well" },
                new() { Day = "Day 5", Emoji = "💪", Activity = strength,     Duration = strengthDur, Focus = "Push day — chest & shoulders" },
                new() { Day = "Day 6", Emoji = "🧘", Activity = "Yoga / Stretch", Duration = "20 mins", Focus = "Mobility & flexibility" },
                new() { Day = "Day 7", Emoji = "😴", Activity = "Rest",        Duration = "—",         Focus = "Recover for next week" },
            },
            "Normal" => new List<WeeklyPlanDay>
            {
                new() { Day = "Day 1", Emoji = "🏃", Activity = cardio,        Duration = cardioDur,   Focus = "Cardio endurance" },
                new() { Day = "Day 2", Emoji = "💪", Activity = strength,     Duration = strengthDur, Focus = "Strength — full body" },
                new() { Day = "Day 3", Emoji = "🧘", Activity = "Yoga / Stretch", Duration = "25 mins", Focus = "Mobility & core" },
                new() { Day = "Day 4", Emoji = "🏃", Activity = cardio,        Duration = cardioDur,   Focus = "Interval training" },
                new() { Day = "Day 5", Emoji = "💪", Activity = strength,     Duration = strengthDur, Focus = "Strength — split routine" },
                new() { Day = "Day 6", Emoji = "🚴", Activity = "Outdoor Activity", Duration = "40 mins", Focus = "Cycle, hike, or swim" },
                new() { Day = "Day 7", Emoji = "😴", Activity = "Rest",        Duration = "—",         Focus = "Recovery day" },
            },
            "Overweight" => new List<WeeklyPlanDay>
            {
                new() { Day = "Day 1", Emoji = "🏃", Activity = cardio,        Duration = cardioDur,   Focus = "Fat-burning zone" },
                new() { Day = "Day 2", Emoji = "💪", Activity = strength,     Duration = strengthDur, Focus = "Full body circuit" },
                new() { Day = "Day 3", Emoji = "🚶", Activity = "Brisk Walk",  Duration = "30 mins",   Focus = "Active recovery" },
                new() { Day = "Day 4", Emoji = "🏃", Activity = cardio,        Duration = cardioDur,   Focus = "Steady-state cardio" },
                new() { Day = "Day 5", Emoji = "💪", Activity = strength,     Duration = strengthDur, Focus = "Resistance training" },
                new() { Day = "Day 6", Emoji = "🧘", Activity = "Yoga / Stretch", Duration = "25 mins", Focus = "Flexibility & stress relief" },
                new() { Day = "Day 7", Emoji = "😴", Activity = "Rest",        Duration = "—",         Focus = "Full recovery" },
            },
            "Obese" => new List<WeeklyPlanDay>
            {
                new() { Day = "Day 1", Emoji = "🚶", Activity = "Walking",     Duration = "20 mins",   Focus = "Low-impact start" },
                new() { Day = "Day 2", Emoji = "🏊", Activity = "Swimming",    Duration = "25 mins",   Focus = "Joint-friendly cardio" },
                new() { Day = "Day 3", Emoji = "😴", Activity = "Rest",        Duration = "—",         Focus = "Hydrate & recover" },
                new() { Day = "Day 4", Emoji = "🚶", Activity = "Walking",     Duration = "25 mins",   Focus = "Build endurance" },
                new() { Day = "Day 5", Emoji = "🧘", Activity = "Gentle Yoga", Duration = "20 mins",   Focus = "Mobility & breathing" },
                new() { Day = "Day 6", Emoji = "🚴", Activity = "Stationary Bike", Duration = "25 mins", Focus = "Low-impact cardio" },
                new() { Day = "Day 7", Emoji = "😴", Activity = "Rest",        Duration = "—",         Focus = "Recover & reflect" },
            },
            _ => new List<WeeklyPlanDay>()
        };
    }

    private static string BuildRecommendation(string category, string gender, string activityLevel, int age)
    {
        string ageTip = age switch
        {
            <= 17 => "As a young person, ensure you're eating enough to support growth and development. ",
            >= 60 => "At your age, preserving muscle mass is key — include resistance training and calcium-rich foods. ",
            _     => string.Empty
        };

        string genderTip = gender.ToLower() switch
        {
            "female" => "Women benefit especially from iron-rich foods and adequate calcium intake. ",
            "male"   => "Men often benefit from higher protein intake to support muscle maintenance. ",
            _        => string.Empty
        };

        string activityTip = activityLevel.ToLower() switch
        {
            "sedentary"         => "You're currently sedentary — aim for at least 30 minutes of light movement daily. ",
            "lightly_active"    => "You're lightly active — try to add one more workout session per week to build consistency. ",
            "moderately_active" => "Your activity level is solid — keep it up and focus on recovery and sleep quality. ",
            "very_active"       => "You're very active — prioritize protein intake and rest days to avoid overtraining. ",
            "extra_active"      => "You have an extremely active lifestyle — make sure you're fueling adequately for your output. ",
            _                   => string.Empty
        };

        string bmiTip = category switch
        {
            "Underweight" => "Your BMI suggests you may be underweight. Focus on a calorie-dense, protein-rich diet and consult a nutritionist if needed.",
            "Normal"      => "Your BMI is in the healthy range. Maintain your balanced diet and regular exercise routine.",
            "Overweight"  => "Your BMI indicates overweight. Reduce added sugars and processed foods, and gradually increase cardio activity.",
            "Obese"       => "Your BMI falls in the obese range. A structured diet and consistent exercise plan are important — consider consulting a healthcare professional.",
            _             => string.Empty
        };

        return $"{ageTip}{genderTip}{activityTip}{bmiTip}".Trim();
    }

    private static List<MealSuggestion> GetMealSuggestions(string category) => category switch
    {
        "Underweight" => new List<MealSuggestion>
        {
            new() { Emoji = "🥚", Name = "Eggs",           Note = "High protein & healthy fats" },
            new() { Emoji = "🍚", Name = "Brown Rice",      Note = "Complex carbs for energy" },
            new() { Emoji = "🥜", Name = "Peanut Butter",   Note = "Calorie-dense & nutritious" },
            new() { Emoji = "🥑", Name = "Avocado",         Note = "Healthy fats & vitamins" },
            new() { Emoji = "🍌", Name = "Banana Smoothie", Note = "Easy calorie boost" },
            new() { Emoji = "🧀", Name = "Full-fat Cheese", Note = "Protein & calcium rich" },
        },
        "Normal" => new List<MealSuggestion>
        {
            new() { Emoji = "🍗", Name = "Grilled Chicken",  Note = "Lean protein & B vitamins" },
            new() { Emoji = "🐟", Name = "Salmon & Quinoa",  Note = "Omega-3 & complete protein" },
            new() { Emoji = "🥗", Name = "Mixed Salad",      Note = "Vitamins & fiber" },
            new() { Emoji = "🍝", Name = "Whole Grain Pasta", Note = "Sustained energy" },
            new() { Emoji = "🫘", Name = "Lentil Soup",      Note = "Plant protein & iron" },
            new() { Emoji = "🍓", Name = "Fresh Fruit Bowl", Note = "Antioxidants & hydration" },
        },
        "Overweight" => new List<MealSuggestion>
        {
            new() { Emoji = "🥦", Name = "Steamed Broccoli", Note = "Low-cal & high fiber" },
            new() { Emoji = "🍗", Name = "Lean Chicken",     Note = "High protein, low fat" },
            new() { Emoji = "🐟", Name = "Grilled Fish",     Note = "Omega-3 & low calorie" },
            new() { Emoji = "🥙", Name = "Turkey Wrap",      Note = "Balanced & filling" },
            new() { Emoji = "🥛", Name = "Greek Yogurt",     Note = "Probiotic & protein-rich" },
            new() { Emoji = "🫘", Name = "Chickpea Salad",   Note = "Fiber-rich & satisfying" },
        },
        "Obese" => new List<MealSuggestion>
        {
            new() { Emoji = "🥣", Name = "Vegetable Soup",   Note = "Very low calorie & filling" },
            new() { Emoji = "🥦", Name = "Steamed Veggies",  Note = "Nutrient-dense, minimal calories" },
            new() { Emoji = "🥚", Name = "Boiled Eggs",      Note = "Protein without the fat" },
            new() { Emoji = "🍚", Name = "Cauliflower Rice", Note = "Low-carb rice alternative" },
            new() { Emoji = "🥗", Name = "Spinach Salad",    Note = "Iron-rich & very low calorie" },
            new() { Emoji = "🐟", Name = "Grilled Tilapia",  Note = "Lean protein, low fat" },
        },
        _ => new List<MealSuggestion>()
    };
}
