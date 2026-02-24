using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RetroDevsAPI.Utils
{
    public class Date
    {
        public static string RelativeDate(DateTime theDate)
        {
            Dictionary<long, string> thresholds = new Dictionary<long, string>();
            int minute = 60;
            int hour = 60 * minute;
            int day = 24 * hour;
            thresholds.Add(60, "{0} segundos");
            thresholds.Add(minute * 2, "un minuto");
            thresholds.Add(45 * minute, "{0} minutos");
            thresholds.Add(120 * minute, "una hora");
            thresholds.Add(day, "{0} horas");
            thresholds.Add(day * 2, "ayer");
            thresholds.Add(day * 30, "{0} dias");
            thresholds.Add(day * 365, "{0} meses");
            thresholds.Add(long.MaxValue, "{0} años");
            long since = (DateTime.Now.Ticks - theDate.Ticks) / 10000000;
            foreach (long threshold in thresholds.Keys) 
            {
                if (since < threshold) 
                {
                    TimeSpan t = new TimeSpan((DateTime.Now.Ticks - theDate.Ticks));
                    return string.Format(thresholds[threshold], (t.Days > 365 ? t.Days / 365 : (t.Days > 0 ? t.Days : (t.Hours > 0 ? t.Hours : (t.Minutes > 0 ? t.Minutes : (t.Seconds > 0 ? t.Seconds : 0))))).ToString());
                }
            }
            return "";
        }

        public static DateTime GetDatetimeByTimestamp(double unixTimeStamp)
        {
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return dateTime;
        }

        public static int GetTimestampFromNow() => (int)DateTimeOffset.Now.ToUnixTimeSeconds();

        public static int GetTimestampFromNowWithExtra(double secondsToAdd)
        {
            DateTime dateTime = DateTime.Now;
            dateTime = dateTime.AddSeconds(secondsToAdd).ToLocalTime();
            DateTimeOffset offset = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
            return (int)offset.ToUnixTimeSeconds();
        }

        public static int GetLast7DaysTimestamp()
        {
            DateTime dateTime = DateTime.Now;
            dateTime = dateTime.AddDays(-7).ToLocalTime();
            DateTimeOffset offset = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
            return (int)offset.ToUnixTimeSeconds();
        }
    }
}