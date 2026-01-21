using ConsoleApp.Plugins;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Ollama;

var builder = Kernel.CreateBuilder();

builder.AddOllamaChatCompletion(
    modelId: "nemotron-3-nano:30b-cloud",
    endpoint: new Uri("http://localhost:11434")
);

var app = builder.Build();

var chatCompletionService = app.GetRequiredService<IChatCompletionService>();

app.Plugins.AddFromType<ProductPlugin>(nameof(ProductPlugin));

OllamaPromptExecutionSettings executionSettings = new()
{
    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
};

var chatHistory = new ChatHistory();

chatHistory.AddMessage(AuthorRole.System, "Você é uma assistente virtual de uma empresa Brasileira, então será necessário responder TUDO em PT-BR.");

do
{
    Console.Write("User > ");
    var input = Console.ReadLine();
    
    if(string.IsNullOrEmpty(input)) continue;
    
    chatHistory.AddMessage(AuthorRole.User, input);
    
    var result = await chatCompletionService.GetChatMessageContentAsync(
        chatHistory, 
        executionSettings,
        kernel: app
    );

    if (string.IsNullOrEmpty(result.Content)) continue;
    
    chatHistory.AddMessage(result.Role, result.Content);

    Console.WriteLine("Assist > " +  result.Content);
} while (true);