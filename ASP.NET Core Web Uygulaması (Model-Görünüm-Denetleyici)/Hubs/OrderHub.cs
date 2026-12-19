using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace UrunSatisPortali.Hubs
{
    public class OrderHub : Hub
    {
        private static int _activeConnections = 0;

        public static int ActiveConnections => Math.Max(0, _activeConnections);

        public override async Task OnConnectedAsync()
        {
            var count = Interlocked.Increment(ref _activeConnections);

            if (Context.User?.Identity?.IsAuthenticated == true)
            {
                if (Context.User.IsInRole("Admin") || Context.User.IsInRole("Manager"))
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, "Admins");
                }

                var userName = Context.User.Identity.Name;
                if (!string.IsNullOrEmpty(userName))
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, $"User_{userName}");
                }
            }

            await Clients.All.SendAsync("ReceiveActiveUserCount", count);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var count = Interlocked.Decrement(ref _activeConnections);
            if (count < 0)
            {
                Interlocked.Exchange(ref _activeConnections, 0);
                count = 0;
            }

            await Clients.All.SendAsync("ReceiveActiveUserCount", count);
            await base.OnDisconnectedAsync(exception);
        }

        // Yönetici panelinden tüm mağaza ziyaretçilerine anlık kampanya/duyuru gönderimi
        [Authorize(Roles = "Admin,Manager")]
        public async Task SendStoreAnnouncement(string title, string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return;

            var sender = Context.User?.Identity?.Name ?? "Yönetici";
            await Clients.All.SendAsync("ReceiveStoreAnnouncement", new
            {
                title = string.IsNullOrWhiteSpace(title) ? "Mağaza Duyurusu" : title.Trim(),
                message = message.Trim(),
                sender,
                time = DateTime.Now.ToString("HH:mm:ss")
            });
        }

        // Yönetici panelinden SignalR bağlantı testi
        [Authorize(Roles = "Admin,Manager")]
        public async Task TriggerTestNotification()
        {
            await Clients.Group("Admins").SendAsync("ReceiveAdminActivity", new
            {
                type = "test",
                title = "SignalR Canlı Bağlantı Testi Başarılı",
                message = "Gerçek zamanlı bildirim servisi aktif olarak çalışıyor.",
                time = DateTime.Now.ToString("HH:mm:ss")
            });
        }
    }
}
