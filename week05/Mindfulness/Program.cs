// Made it so that the reflection class shows all the questions before showing a duplicate question

using System;

class Program
{
    static void Main(string[] args)
    {
        int choice = 0;

        while (choice != 4)
        {
            Console.Clear();
            Console.WriteLine("Menu Options: ");
            Console.WriteLine(" 1. Start breathing activity");
            Console.WriteLine(" 2. Start reflecting activity");
            Console.WriteLine(" 3. Start listing activity");
            Console.WriteLine(" 4. Quit");
            Console.WriteLine("Select a choice from the menu");
            choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                BreathingActivity breathing = new BreathingActivity("Breathing", "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.");
                breathing.Run();
            }
            else if (choice == 2)
            {
                ReflectingActivity reflecting = new ReflectingActivity("Reflecting", "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.");
                reflecting.Run();
            }
            else if (choice == 3)
            {
                ListingActivity listing = new ListingActivity("Listing", "This activity will help you reflect on the googd things in your life by having you list as many things as you can in a certain area.");
                listing.Run();
            }
            else if (choice == 4)
            {
                Console.WriteLine("Quiting Program");
            }
            else
            {
                Console.WriteLine("You did not choose an option shown, please press enter to try again");
                Console.ReadLine();
            }
        }
    }
}