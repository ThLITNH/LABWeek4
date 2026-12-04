using System;

namespace Lab3TheoL //We can also use namespace MyApp; and no brackets
{
    public class Program
    {
        static void Main (string[] args)
        {
            Console.WriteLine("Hello, World!");
            string firstSubject = "Java";
            string secondSubject = "C#";
            Console.WriteLine("Que se passo");
            Console.WriteLine("Old el passo ?");
            Console.WriteLine("No no Jose");
            Console.WriteLine("Learning "+ firstSubject);
            //Another Way: $ + {}
            Console.WriteLine($"then we can learn {secondSubject}");

            string college ="   Efrei   ";
            string trimedCollege = college.Trim();

            string company = "ibm";
            Console.WriteLine(company.ToUpper());

            //numbers:

            int x=1;
            decimal y=1.5M; // adding M for deciMal
            double z=56.67;
            float a=89.5f;//adding f for float

            string num1 = "75";
            string num2 = "73.56";
            string total1 = num1 + num2;
            double total2 = int.Parse(num1) + double.Parse(num2);

            //Hard-coding the values (manually assigning true/false)
            bool liveInTo = false;
            bool workInTo = true;
            bool studyInTo = false;

            if (liveInTo || workInTo || studyInTo)
            {
                Console.WriteLine("You can have a library card!");
            }
            else
            {
                Console.WriteLine("You cannot have a library card!");
            }

            string fruit = "apple";
            switch (fruit)
            {
                case "apple":
                    Console.WriteLine("the fruit is apple");
                    break;
                case "lemon":
                    Console.WriteLine("the fruit is lemon");
                    break;
                case "orange":
                    Console.WriteLine("the fruit is orange");
                    break;
                case "banana":
                    Console.WriteLine("the fruit is banana");
                    break;
                default:
                    Console.WriteLine("AHAHAHAHAH hmmmmm so you like "+ fruit);
                    break;                
            }

            string[] namesArray = new string[4]; //max length is 4;

            namesArray[0] = "Margaux";
            namesArray[1] = "Margot";
            namesArray[2] = "Margo";
            namesArray[3] = "Margaut";

            //create//declare and initialize a new array

            string[] citiesArray = ["Toronto","Paris","Athen","Blois (the best)"]; //max length is 4;

            List<string> citiesList = [];
            citiesList.Add("New Delhi");
            citiesList.Add("Tokyo");

            List<string> colors = new List<string> {"Red", "Green", "Blue"};

        }//Main
    }//Class
}


