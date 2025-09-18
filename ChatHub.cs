using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

public class ChatHub : Hub
{
    // Method client can call
    public async Task SendMessage(string user, string message)
    {
        // Send message to all connected clients
        await Clients.All.SendAsync("ReceiveMessage", user, message);
    }
}
