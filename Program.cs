var builder = WebApplication.CreateBuilder(args);

// Add SignalR BEFORE builder.Build()
builder.Services.AddSignalR();

var app = builder.Build();

app.UseDefaultFiles();   // so / will load index.html automatically
app.UseStaticFiles();

// Map the hub
app.MapHub<ChatHub>("/chatHub");

app.Run();


