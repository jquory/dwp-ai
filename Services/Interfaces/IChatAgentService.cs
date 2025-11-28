using dwp_ai.DTO;

namespace dwp_ai.Services.Interfaces;

public interface IChatAgentService
{
    Task<AgentResponse> ProcessCommand(string message);
}