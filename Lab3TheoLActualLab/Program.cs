using System;
using Lab3TheoLActualLab;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ramen ramen = new Ramen(["shrimp","pork","sushimi"],1.5,100.00,"Soba");
            ramen.AddToping("fried Onion");
            ramen.PrintRamen();
        }
    }
}