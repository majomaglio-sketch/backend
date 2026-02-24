namespace RetroDevsAPI.Network.Packets.Outgoing{
    public class Data
    {
        public string type { get; set; }
        public dynamic data { get; set; }
        
        public Data(string type, dynamic data){
            this.type = type;
            this.data = data;
        }
    }
}