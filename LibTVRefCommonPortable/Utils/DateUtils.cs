using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibTVRefCommonPortable.Utils
{
    public class DateUtils
    {
        private static Random seed = new Random();

        public static DateTime GetRandomDate()
        {
            DateTime baseDate = new DateTime(2015, 1, 1);
            return baseDate.AddDays(seed.Next((DateTime.Now - baseDate).Days));
        }
    }
}
