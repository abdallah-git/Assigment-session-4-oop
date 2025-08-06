using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment
{
    internal class Duration
    {

        public int Hours { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }




        public Duration(int hours, int minutes, int seconds)
        {
            Hours = hours;
            Minutes = minutes;
            Seconds = seconds;
        }



        //public Duration(int totalSeconds)
        //{
        //    Hours = totalSeconds / 3600;
        //    totalSeconds %= 3600;

        //    Minutes = totalSeconds / 60;
        //    Seconds = totalSeconds % 60;
        //}

        public Duration(int totalSeconds)
        {
            Hours = totalSeconds / 3600;
            totalSeconds %= 3600;

            Minutes = totalSeconds / 60;
            Seconds = totalSeconds % 60;
        }



        public Duration()
        {
            Hours = 0;
            Minutes = 0;
            Seconds = 0;
        }



        public override string ToString()
        {
            return $"Hours: {Hours}, Minutes: {Minutes}, Seconds: {Seconds}";
        }



        public override int GetHashCode()
        {
            return Hours.GetHashCode() ^  Minutes.GetHashCode()  ^ Seconds.GetHashCode();



        }




        public static Duration operator +(Duration d1, Duration d2)
        {
            return new Duration(
                d1.Hours + d2.Hours,
                d1.Minutes + d2.Minutes,
                d1.Seconds + d2.Seconds
            );
        }



        public static Duration operator +(Duration d, int seconds)
        {
            int totalSeconds = (d.Hours * 3600) + (d.Minutes * 60) + d.Seconds + seconds;
            return new Duration(totalSeconds);
        }



      
        public static Duration operator ++(Duration d)
        {
            return new Duration(d.Hours, d.Minutes + 1, d.Seconds);
        }



        public static Duration operator --(Duration d)
        {
            return new Duration(d.Hours, d.Minutes -  1, d.Seconds);
        }





        // D1= D1 -D2 ???????





        public static bool operator >(Duration d1, Duration d2)
        {
            int total1 = (d1.Hours * 3600) + (d1.Minutes * 60) + d1.Seconds;
            int total2 = (d2.Hours * 3600) + (d2.Minutes * 60) + d2.Seconds;

            return total1 > total2;
        }


        public static bool operator <(Duration d1, Duration d2)
        {
            int total1 = (d1.Hours * 3600) + (d1.Minutes * 60) + d1.Seconds;
            int total2 = (d2.Hours * 3600) + (d2.Minutes * 60) + d2.Seconds;

            return total1 < total2;
        }















    }
}
