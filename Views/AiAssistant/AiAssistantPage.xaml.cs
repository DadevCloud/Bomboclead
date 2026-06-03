using Bomboclead.App.Services.AI;

namespace Bomboclead.App.Views.AiAssistant;

public partial class AiAssistantPage : ContentPage
{
    private readonly OpenAiService _openAiService;

    public AiAssistantPage(OpenAiService openAiService)
    {
        InitializeComponent();
        _openAiService = openAiService;
    }

    private async void OnSendClicked(object sender, EventArgs e)
    {
        string userMessage = MessageEditor.Text;

        if (string.IsNullOrWhiteSpace(userMessage))
        {
            await DisplayAlert("Error", "Escribe un mensaje para el asistente.", "Aceptar");
            return;
        }

        AddMessage($"Tú: {userMessage}", true);
        MessageEditor.Text = string.Empty;

        var thinkingFrame = AddMessage("IA: Pensando...", false);

        string response = await _openAiService.AskAssistantAsync(userMessage);

        if (thinkingFrame.Content is Label thinkingLabel)
        {
            thinkingLabel.Text = $"IA: {response}";
        }

        await ChatScrollView.ScrollToAsync(ChatContainer, ScrollToPosition.End, true);
    }

    private Frame AddMessage(string text, bool isUser)
    {
        var label = new Label
        {
            Text = text,
            TextColor = Colors.White,
            FontSize = 15
        };

        var frame = new Frame
        {
            Padding = 12,
            CornerRadius = 18,
            MaximumWidthRequest = 310,
            BackgroundColor = isUser ? Color.FromArgb("#7E57C2") : Color.FromArgb("#2D2D2D"),
            HorizontalOptions = isUser ? LayoutOptions.End : LayoutOptions.Start,
            Content = label
        };

        ChatContainer.Children.Add(frame);

        return frame;
    }
}