using Microsoft.AspNetCore.SignalR;

namespace Assignment1_Events.Hubs
{
    public class EventHub : Hub
    {
        public async Task JoinEventGroup(string eventGroup)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, eventGroup);
        }

        public async Task JoinOrganizerGroup(string organizerGroup)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, organizerGroup);
        }

        public async Task LeaveEventGroup(string eventGroup)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, eventGroup);
        }

        public async Task LeaveOrganizerGroup(string organizerGroup)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, organizerGroup);
        }
    }
}