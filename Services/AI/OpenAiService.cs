using OpenAI.Chat;

namespace Bomboclead.App.Services.AI;

public class OpenAiService
{
    private readonly ChatClient _chatClient;

    public OpenAiService()
    {
        string apiKey = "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";

        _chatClient = new ChatClient(
            model: "gpt-4o-mini",
            apiKey: apiKey);
    }

    public async Task<string> AskAssistantAsync(string userMessage)
    {
        try
        {
            string systemMessage =
                "Eres un asistente de apoyo para una app de calendario menstrual llamada Bomboclead. " +
                "Das recomendaciones generales, claras y responsables sobre síntomas, ciclo menstrual, bienestar y autocuidado. " +
                "No das diagnósticos médicos. Si el dolor es fuerte, persistente o hay síntomas graves, recomiendas acudir a un profesional de salud.";

            ChatCompletion completion = await _chatClient.CompleteChatAsync(
                new SystemChatMessage(systemMessage),
                new UserChatMessage(userMessage));

            return completion.Content[0].Text;
        }
        catch
        {
            return "No se pudo conectar con la inteligencia artificial. Verifica tu conexión o API Key.";
        }
    }
}