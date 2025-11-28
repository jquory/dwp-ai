using dwp_ai.DTO;
using dwp_ai.Entities;
using dwp_ai.Services.Interfaces;

namespace dwp_ai.Services;

public class DocumentService(ApplicationDbContext context) : IDocumentService
{
    public async Task<AgentResponse> CreateDocument(Dictionary<string, object> parameters, string requestId)
    {
        var activity = new List<ActivityLogs>();
        
        activity.Add(new ActivityLogs
        {
            Action = "CreateDocument",
            Description = $"Initial Execution",
            SessionId = requestId
        });
        
        var title = parameters.GetValueOrDefault("title")?.ToString();
        var content = parameters.GetValueOrDefault("content")?.ToString() ?? "";

        if (string.IsNullOrEmpty(title))
        {
            activity.Add(new ActivityLogs
            {
                Action = "CreateDocument",
                Description = $"Validation catch - Title document is empty",
                SessionId = requestId
            });
            return new AgentResponse
            {
                Success = false,
                Action = "display",
                Message = "Please provide a title for the document"
            };
        }
        
        var dummyId = Guid.NewGuid();
        
        activity.Add(new ActivityLogs
        {
            Action = "CreateDocument",
            Description = $"Finish successful execution",
            SessionId = requestId
        });

        context.ActivityLogs.AddRange(activity);
        
        return new AgentResponse
        {
            Success = true,
            Action = "redirect",
            Message = $"Document '{title}' created successfully {content}",
            Data = new { documentId = dummyId },
            Url = $"/documents/{dummyId}"
        };
    }

    public async Task<AgentResponse> ListDocuments(string requestId)
    {
        var activity = new List<ActivityLogs>();
        
        activity.Add(new ActivityLogs
        {
            Action = "List Documents",
            Description = $"Execute List documents",
            SessionId = requestId
        });
        context.ActivityLogs.AddRange(activity);
        
        return new AgentResponse
        {
            Success = true,
            Action = "display",
            Message = "Found 12 documents",
            Data = Guid.NewGuid()
        };
    }

    public async Task<AgentResponse> EditDocument(Dictionary<string, object> parameters, string requestId)
    {
        var activity = new List<ActivityLogs>();
        activity.Add(new ActivityLogs
        {
            Action = "EditDocument",
            Description = $"Validation catch - Function not implemented",
            SessionId = requestId
        });
        context.ActivityLogs.AddRange(activity);
        
        throw new NotImplementedException();
    }

    public async Task<AgentResponse> GetDocument(Dictionary<string, object> parameters, string requestId)
    {
        var activity = new List<ActivityLogs>();
        activity.Add(new ActivityLogs
        {
            Action = "GetDocument",
            Description = $"Successfully retrieved document",
            SessionId = requestId
        });
        var id = parameters.GetValueOrDefault("id")?.ToString();
        var title = parameters.GetValueOrDefault("title")?.ToString();

        context.ActivityLogs.AddRange(activity);
        return new AgentResponse
        {
            Success = true,
            Action = "redirect",
            Url = $"/documents/{id}",
            Data = title ?? ""
        };
    }

    public async Task<AgentResponse> DeleteDocument(Dictionary<string, object> parameters, string requestId)
    {
        var activity = new List<ActivityLogs>();
        activity.Add(new ActivityLogs
        {
            Action = "DeleteDocument",
            Description = $"successful deletion",
            SessionId = requestId
        });
        context.ActivityLogs.AddRange(activity);
        throw new NotImplementedException();
    }
}