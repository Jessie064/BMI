namespace BmiApi.Models;

public class BmiRequest
{
    public double Height { get; set; }
    public double Weight { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string ActivityLevel { get; set; } = string.Empty;
}
