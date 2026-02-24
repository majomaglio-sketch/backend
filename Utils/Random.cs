using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RetroDevsAPI.Utils
{
    public class Random
    {
        public static string GenerateRandomString()
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz123456789";
            var stringChars = new char[25];
            var random = new System.Random();

            for (int i = 0; i < stringChars.Length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            var finalString = new String(stringChars);
            return finalString;
        }
    }
}