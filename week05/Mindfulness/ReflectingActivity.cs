using System;
using System.Collections.Generic;

public class ReflectingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;

    public ReflectingActivity(string name, string description)
    {
        _name = name;
        _description = description;
        _prompts = new List<string>()
        {
            "Think of a time you overcame something difficult.",
            "Think of a time you helped someone else.",
            "Think of a time you felt the Spirit."
        };
        _questions = new List<string>()
        {
            "Why was the experience meaningful to you?",
            "What did you learn from the experience?",
            "What emotions were you having during the experience?",
            "What made this experience difficult or easy?",
            "How can you use this experince in the future?"
        };
    }

    public void Run()
    {
        Console.Clear();
        DisplayStartingMessage();
        Console.WriteLine("");
        Console.WriteLine("Consider the following prompt:");
        DisplayPrompt();
        Console.WriteLine("");
        Console.WriteLine("When you have something in mind, press Enter to continue.");
        Console.ReadLine();
        ShowCountDown(5);

        DateTime endTime = DateTime.Now.AddSeconds(_duration);
        while (DateTime.Now < endTime)
        {
            DisplayQuestions();
            ShowSpinner(3);
        }

        DisplayEndingMessage();

    }

    public string GetRandomPrompt()
    {
        Random random = new Random();
        string prompt = _prompts[random.Next(_prompts.Count)];
        return prompt;
    }

    public string GetRandomQuestion()
    {
        if (_questions.Count == 0)
        {
            _questions = new List<string>()
            {
                "Why was the experience meaningful to you?",
                "What did you learn from the experience?",
                "What emotions were you having during the experience?",
                "What made this experience difficult or easy?",
                "How can you use this experince in the future?"
            };
        }
        
        Random random = new Random();
        int index = random.Next(_questions.Count);
        string question = _questions[index];
        _questions.RemoveAt(index);
        return question;
    }

    public void DisplayPrompt()
    {
        Console.WriteLine(GetRandomPrompt());
    }

    public void DisplayQuestions()
    {
        Console.WriteLine(GetRandomQuestion());
    }
}