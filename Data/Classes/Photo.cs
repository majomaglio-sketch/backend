namespace RetroDevsAPI.Data.Classes{
    public class Photo{
        public int id { get; set; }
        public FriendlyAccount user { get; set; }
        public string date { get; set; }
        public string photo { get; set; }
    }
}