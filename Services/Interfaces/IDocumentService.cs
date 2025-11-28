using dwp_ai.DTO;

namespace dwp_ai.Services.Interfaces;

public interface IDocumentService
{
    Task<AgentResponse> CreateDocument(Dictionary<string, object> parameters, string requestId);
    Task<AgentResponse> ListDocuments(string requestId);
    Task<AgentResponse> EditDocument(Dictionary<string, object> parameters, string requestId);
    Task<AgentResponse> GetDocument(Dictionary<string, object> parameters, string requestId);
    Task<AgentResponse> DeleteDocument(Dictionary<string, object> parameters, string requestId);
}