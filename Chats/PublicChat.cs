using Microsoft.AspNetCore.SignalR;

namespace ChatProject.Chats;

public class PublicChat : Hub
{
    public async Task SendMessage(string user, string message)
    {
        await Clients.All.SendAsync("ReceiveMessage", user, message);
    }
}