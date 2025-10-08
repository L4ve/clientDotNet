using chaty;
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

ChatHistory chatHistory = new ChatHistory();
chatHistory.AddMessage(new ChatMessage("Alice", "Hello!"));
chatHistory.AddMessage(new ChatMessage("User", "How can i assist you today"));
chatHistory.AddMessage(new ChatMessage("User", "Tell me a joke"));



app.MapGet("/", () => "Hello World!");

app.MapGet("/chat", (DateTime? timestamp) =>
{
    if (timestamp == null)
        return chatHistory.GetLast(10);
    return chatHistory.GetMessagesAfter(timestamp ?? DateTime.Now);
});

app.Run();


