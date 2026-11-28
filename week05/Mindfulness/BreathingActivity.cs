public class BreathingActivity : Activity
{
    public BreathingActivity(string name, string description)
    {
        _name = name;
        _description = description;
    }
    
    public void Run()
    {
        Console.Clear();
        DisplayStartingMessage();

        DateTime Time = DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < Time)
        {
            Console.WriteLine("Breathe in...");
            ShowCountDown(6);

            Console.WriteLine("Breath Out...");
            ShowCountDown(6);
        }

        DisplayEndingMessage();
    }
}