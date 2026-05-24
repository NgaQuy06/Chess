using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Protocol;

namespace Server
{
    public class TrungTamDieuKhien
    {
        public override async Task OnConnectedAsync()
        {
            Console.WriteLine(Context.UserIdentifier + " đã kết nối đến máy chủ vào lúc " + DateTime.Now);
            await base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            Console.WriteLine(Context.UserIdentifier + " đã rời khỏi máy chủ vào lúc " + DateTime.Now);
            return base.OnDisconnectedAsync(exception);
        }
    }

    public class CustomUserIdProvider : IUserIdProvider
    {
        public string GetUserIdAsync(HubConnectionContext connection)
        {
            return connection.GetHttpContext().Request.Query["tenDN"];
        }
    }
}
