using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Hello! What's your name?");
        string name = Console.ReadLine();

        bool devam = true;

        while (devam)
        {
            Console.WriteLine("\nHow are you feeling today?");
            Console.WriteLine("happy / tired / angry / sad / leave");
            string Mood = Console.ReadLine().ToLower();

            if (Mood == "happy")
            {
                Console.WriteLine($"Great to hear that, {name}! Code flows with a great mind");
            }
            else if (Mood == "tired")
            {
                Console.WriteLine("Take a short break, drink a cup of coffee, then get back to coding! 😊");
            }
            else if (Mood == "angry")
            {
                Console.WriteLine("Debugging may be frusrating sometimes... Take a deep breath and try again! 😌");
            }
            else if (Mood == "leave")
            {
                Console.WriteLine("Goodbye! Have a great day!");
                devam = false;
            }
            else
            {
                Console.WriteLine("I'm not sure how to respond to that feeling, but keep coding");
            }
        }
    }
}