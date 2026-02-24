using System.Collections.Generic;

namespace RetroDevsAPI.Data.Classes{
    public class Rank{
        public int id { get; set; }
        public string name { get; set; }
        public List<FriendlyStaffAccount> staffs { get; set;} = new List<FriendlyStaffAccount>();
    }
}