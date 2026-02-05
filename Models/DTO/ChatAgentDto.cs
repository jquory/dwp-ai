namespace dwp_ai.DTO;

public class AgentAction
{
    public string Action { get; set; }
    public Dictionary<string, object> Params { get; set; }
}

public class AgentResponse
{
    public bool Success { get; set; }
    public string Action { get; set; }  // value : "redirect", "display", "error"
    public string Message { get; set; }
    public object Data { get; set; }
    public string Url { get; set; }
}

public class ChatAgentResponse
{
    public List<Candidate> Candidates { get; set; }
}

public class Candidate
{
    public Content Content { get; set; }
}

public class Content
{
    public List<Part> Parts { get; set; }
}

public class Part
{
    public string Text { get; set; }
}