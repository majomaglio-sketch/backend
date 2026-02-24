using System;
namespace RetroDevsAPI.Utils
{
    public class General
    {
        public static Data.Classes.FriendlyAccount getFriendlyAccountByAccount(Data.Classes.Account account){
            return new Data.Classes.FriendlyAccount(){
                id = account.id,
                figure = account.figure,
                username = account.username,
                motto = account.motto,
                credits = account.credits,
                diamonds = account.diamonds,
                duckets = account.duckets
            };
        }
    }
}