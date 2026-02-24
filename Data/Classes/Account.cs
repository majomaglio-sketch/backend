using System.Collections.Generic;

namespace RetroDevsAPI.Data.Classes{
    public class Account{
        public int id { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string figure { get; set; }
        public string username { get; set; }
        public string motto { get; set; }
        public int credits { get; set; }
        public int diamonds { get; set; }
        public int duckets { get; set; }
        public int rank { get; set; }
        public int registerDate { get; set; }
        public int lastOnline { get; set; }
        public string sso_nitro { get; set; }
        public string sso_cms { get; set; }
        public string discordId { get; set; }
        public int viewPoints { get; set; }
    }
}