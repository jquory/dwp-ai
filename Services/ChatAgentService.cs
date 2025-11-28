using System.Text;
using System.Text.Json;
using dwp_ai.DTO;
using dwp_ai.Entities;
using dwp_ai.Services.Interfaces;
using dwp_ai.Shared;
using dwp_ai.Shared.Constants;
using Microsoft.Extensions.Options;

namespace dwp_ai.Services;

public class ChatAgentService(
    ApplicationDbContext context, 
    IOptions<AppSettings> settings,
    IHttpClientFactory httpClientFactory,
    IDocumentService documentService) : IChatAgentService
{
    private readonly AppSettings _settings = settings.Value;
    
    public async Task<AgentResponse> ProcessCommand(string message)
    {
        try
        {
            var activity = new List<ActivityLogs>();
            var requestId = Guid.NewGuid().ToString();
            activity.Add(new ActivityLogs
            {
                Action = "ProcessCommand",
                Description = "Initial call process command function",
                SessionId = requestId
            });
            // Step 1: Get parsed intent from Gemini
            var parsedAction = await ParseIntent(message, requestId);
            
            if (parsedAction == null)
            {
                activity.Add(new ActivityLogs
                {
                    Action = "ProcessCommand",
                    Description = "Failed to parse intent",
                    SessionId = requestId
                });
                return new AgentResponse
                {
                    Success = false,
                    Action = "error",
                    Message = "Failed to parse your request"
                };
            }
            
            activity.Add(new ActivityLogs
            {
                Action = "ProcessCommand",
                Description = "Successful parsing intent",
                SessionId = requestId
            });

            activity.Add(new ActivityLogs
            {
                Action = "ProcessCommand",
                Description = "Initiate ExecuteAction",
                SessionId = requestId
            });
            // Step 2: Execute the action
            var result = await ExecuteAction(parsedAction, requestId);
            
            activity.Add(new ActivityLogs
            {
                Action = "ProcessCommand",
                Description = "Successful ExecuteAction",
                SessionId = requestId
            });
            
            activity.Add(new ActivityLogs
            {
                Action = "ProcessCommand",
                Description = "Process finished successfully",
                SessionId = requestId
            });
            
            context.ActivityLogs.AddRange(activity);
            await context.SaveChangesAsync();
            return result;
        }
        catch (Exception e)
        {
            return new AgentResponse
            {
                Success = false,
                Action = "error",
                Message = e.Message
            };
        }
    }

    private async Task<AgentAction?> ParseIntent(string message, string requestId)
    {
        var activity = new List<ActivityLogs>();
        activity.Add(new ActivityLogs
        {
            Action = "Parsing Intent - Initial intent",
            Description = "Initial parsing intent",
            SessionId = requestId
        });
        var data = new
        {
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[]
                    {
                        new { text = $"{AgentPrompt.SystemPrompt}\n\nUser command: {message}" }
                    }
                }
            },
            generationConfig = new
            {
                temperature = 0.1,  // Low temperature for consistent parsing
                responseMimeType = "application/json"
            }
        };
        
        activity.Add(new ActivityLogs
        {
            Action = "Parsing Intent - HIT Gemini API",
            Description = $"Setup command message from user -> {message}",
            SessionId = requestId
        });
        
        var url = $"{_settings.Gemini.BaseUrl}/models/{_settings.Gemini.Model}:generateContent";
        var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.Add("x-goog-api-key", _settings.Gemini.ApiKey);
        request.Content = new StringContent(
            JsonSerializer.Serialize(data),
            Encoding.UTF8,
            "application/json");
        
        activity.Add(new ActivityLogs
        {
            Action = "Parsing Intent - HIT Gemini API",
            Description = $"Setup request to gemini AI {request}",
            SessionId = requestId
        });

        var httpClient = httpClientFactory.CreateClient();
        var response = await httpClient.SendAsync(request);
        
        activity.Add(new ActivityLogs
        {
            Action = "Parsing Intent - HIT Gemini API",
            Description = $"Finised Hit Gemini API with response {response}",
            SessionId = requestId
        });

        if (!response.IsSuccessStatusCode)
        {
            activity.Add(new ActivityLogs
            {
                Action = "Parsing Intent - HIT Gemini API",
                Description = $"Failed Hit Gemini API with response {response}",
                SessionId = requestId
            });
            return null;
        }

        var responseContent = await response.Content.ReadAsStringAsync();
        var geminiResponse = JsonSerializer.Deserialize<ChatAgentResponse>(
            responseContent, 
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        var jsonText = geminiResponse?.Candidates[0].Content.Parts[0].Text;
        
        activity.Add(new ActivityLogs
        {
            Action = "Parsing Intent - HIT Gemini API",
            Description = $"Success Hit Gemini API with response : {jsonText}",
            SessionId = requestId
        });
        
        // Parse the JSON response from Gemini
        var parsed = JsonSerializer.Deserialize<AgentAction>(
            jsonText!, 
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        
        activity.Add(new ActivityLogs
        {
            Action = "Parsing Intent - HIT Gemini API",
            Description = $"Finised Hit Gemini API and parsing intent : {parsed}",
            SessionId = requestId
        });
        
        context.ActivityLogs.AddRange(activity);

        return parsed;
    }
    
    private async Task<AgentResponse> ExecuteAction(AgentAction action, string requestId)
    {
        var activity = new List<ActivityLogs>();
        activity.Add(new ActivityLogs
        {
            Action = "Initial Execute Action",
            Description = $"Executing action: {action}",
            SessionId = requestId
        });
        context.ActivityLogs.AddRange(activity);
        
        return action.Action.ToLower() switch
        {
            "create_document" => await documentService.CreateDocument(action.Params, requestId),
            "list_documents" => await documentService.ListDocuments(requestId),
            "get_document" => await documentService.GetDocument(action.Params, requestId),
            "delete_document" => await documentService.DeleteDocument(action.Params, requestId),
            "update_document" => await documentService.EditDocument(action.Params, requestId),
            _ => new AgentResponse
            {
                Success = false,
                Action = "display",
                Message = "I didn't understand that command. Try: 'create a document titled Project Proposal'"
            }
        };
    }
}