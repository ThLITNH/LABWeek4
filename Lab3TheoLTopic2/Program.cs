using System;

namespace Lab3TheoLTopic2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            double lbValue = 32;
            double kgvalue = ConvertLbToKg(lbValue);
        }//Main

        //methods : inside our class but outside the Main() method

        //method converting LBS to KG:
        //Formula  : LB -> GK = divide by 2.20462262

        public static double ConvertLbToKg(double lb)
        {
            return lb / 2.20462262;
        }
    }//Class
}