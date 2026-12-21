
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace NoteKeeper.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            await Clients.Caller.SendAsync(
                "ReceiveNotification",
                "Connected to NoteKeeper notifications."
            );

            await base.OnConnectedAsync();
        }
    }
}
