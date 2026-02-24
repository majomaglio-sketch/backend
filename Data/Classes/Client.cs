using WebSocketSharp.NetCore;
using System.Net;

namespace RetroDevsAPI.Data.Classes
{
    public class Client
    {
        public WebSocket webSocket { get; set; } = null;
        public Account account { get; set; } = null; 
    }
}