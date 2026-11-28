using System;
using System.Collections.Generic;

public class ListingActivity : Activity
{
    private int _count;
    private List<string> _prompts;

    public ListingActivity(string name, string description)
    {
        _name = name;
        _description = description;
        _prompts = new List<string>()
        {
            "Who do you appreciate?",
            "What personal strengths do you have?",
            "What are things you are grateful for?"
        };
    }

    public void Run()
    {
        Console.Clear();
        DisplayStartingMessage();
        Console.WriteLine("List as many responses as you can to the following prompt: ");
        GetRandomPrompt();

        Console.WriteLine("You may begin in: ");
        ShowCountDown(5);

        GetListFromUser();
        Console.WriteLine($"You listed {_count} items!");

        DisplayEndingMessage();
    }

    public void GetRandomPrompt()
    {
        Random random = new Random();
        Console.WriteLine(_prompts[random.Next(_prompts.Count)]);
    }

    public List<string> GetListFromUser()
    {
        List<string> responses = new List<string>();
        DateTime endTime = DateTime.Now.AddSeconds(_duration);
        while (DateTime.Now < endTime)
        {
            Console.WriteLine(">");
            responses.Add(Console.ReadLine());
            _count++;
        }
        return responses;
    }
}