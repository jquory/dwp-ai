namespace dwp_ai.Shared;

public class AppSettings
{
    public Gemini Gemini { get; set; }
}

public class Gemini
{
    public string ApiKey { get; set; }
    public string BaseUrl { get; set; }
    public string Model { get; set; }
}