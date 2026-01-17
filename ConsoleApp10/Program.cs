using System;
using System.IO;
using System.Text.RegularExpressions;
using NLog;



namespace Module13_Task1
{
    class Program
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        static void Main()
        {
            logger.Info("Application started");

            Console.WriteLine("Enter the path to the text file:");
            string path = Console.ReadLine();

            if (!File.Exists(path))
            {
                logger.Error("File not found");
                Console.WriteLine("File not found");
                return;
            }

            string text = File.ReadAllText(path);
            string[] sentences = Regex.Split(text, @"(?<=[.!?])");

            Console.WriteLine("Choose search pattern  :  ");
            Console.WriteLine("1 -at least one lowercase English letter ");
            Console.WriteLine("2 - at least one digit  ");
            Console.WriteLine("3- at least one uppercase English letter ");

            string choice = Console.ReadLine();
            Regex pattern = null;

            switch (choice)
            {
                case "1":
                    pattern = new Regex("[a-z]");
                    logger.Info("Lowercase letter search selected ");
                    break;

                case "2":
                    pattern = new Regex("[0-9]");
                    logger.Info(" Digit search selected");
                    break;

                case "3":
                    pattern = new Regex("[A-Z]");
                    logger.Info(" Uppercase letter search selected");
                    break;

                default:
                    logger.Warn("Invalid user choice ");
                    Console.WriteLine("Invalid choice  ");
                    return;
            }

            Console.WriteLine("\n Search result : \n ");

            foreach (string sentence in sentences)
            {
                if (pattern.IsMatch(sentence))
                {
                    Console.WriteLine(sentence.Trim());
                    logger.Info("Sentence found  : " + sentence.Trim());
                }
            }

            logger.Info("Application finished ");
        }
    }
}
