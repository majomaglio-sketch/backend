namespace RetroDevsAPI.Data.Classes{
    public class Tweet{
        public int id { get; set; }
        public FriendlyAccount user { get; set; }
        public string tweet { get; set; }
        public int date { get; set; }
    }
}