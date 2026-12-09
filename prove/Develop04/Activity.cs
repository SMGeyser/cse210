using NAudio.Wave;
using System.Threading.Tasks;
public class Activity
{
    protected string _name;
    protected string _desc;
    private int _duration;
    public Activity(){}
    public void ShowPrologue()
    {
        Console.WriteLine($"\nWelcome to the {_name} Activity!");
    }
    public int GetDuration()
    {
        Console.Write("How long would you like this activity to last? ");
        string duraIn = Console.ReadLine();
        _duration = int.Parse(duraIn);
        return _duration;
    }
    public void ShowSpinner()
    {
        List<string> spinner = ["|", "/", "-", "\\", "|", "/", "-", "\\"];
        foreach (string stage in spinner)
        {
            Console.Write($"\r{stage}");
            Thread.Sleep(250);
        }
        Console.Write("\r");
    }
    public void ShowEpilogue()
    {
        Console.WriteLine($"\nIt has been {_duration} Seconds!");
        Console.WriteLine($"Thank you for doing the {_name}!\n");
    }
}

public class Breathing : Activity
{
    public Breathing() : base()
    {
        _name = "Breathing Activity";
        _desc = "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing";
    }
    public void PlayBreathing() {
        ShowPrologue();
        int duration = GetDuration();
        DateTime _startTime = DateTime.Now;
        DateTime _endTime = _startTime.AddSeconds(duration);
        while (_startTime < _endTime)
        {
            Console.Write("Breathe in...");
            ShowSpinner();
            ShowSpinner();
            Console.WriteLine("Breathe out...");
            ShowSpinner();
            ShowSpinner();
            _startTime = DateTime.Now;
        }
        ShowEpilogue();
    }
}

public class Listing : Activity
{
    List<string> _list = new List<string>();
    public Listing() : base()
    {
        _name = "Listing Activity";
        _desc = "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area";
        _list = ["Who are people that you appreciate?", "What are personal strengths of yours?", "Who are people that you have helped this week?", "When have you felt the Holy Ghost this month?", "Who are some of your personal heroes?"];
    }
    public void PlayListing()
    {
        ShowPrologue();
        int duration = GetDuration();
        DateTime _startTime = DateTime.Now;
        DateTime _endTime = _startTime.AddSeconds(duration);
        int randomIndex = Random.Shared.Next(_list.Count);
        string _activity = _list[randomIndex];
        Console.WriteLine(_activity);
        while (_startTime < _endTime)
        {
            Console.Write("- ");
            Console.ReadLine();
            _startTime = DateTime.Now;
        }
        ShowEpilogue();
    }
}

public class Reflection : Activity
{
    List<string> _startMessages = new List<string>();
    List<string> _questions = new List<string>();
    public Reflection() : base()
    {
        _name = "Reflection Activity";
        _desc = "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life";
        _startMessages = ["Think of a time when you stood up for someone else", "Think of a time when you did something really difficult", "Think of a time when you helped someone in need", "Think of a time when you did something truly selfless"];
        _questions = ["Why was this experience meaningful to you?", "Have you ever done anything like this before?", "How did you get started?", "How did you feel when it was complete?", "What made this time different than other times when you were not as successful?", "What is your favorite thing about this experience?", "What could you learn from this experience that applies to other situations?", "What did you learn about yourself through this experience?", "How can you keep this experience in mind in the future?"];
    }
    public void playReflection()
    {
        ShowPrologue();
        int duration = GetDuration();
        DateTime _startTime = DateTime.Now;
        DateTime _endTime = _startTime.AddSeconds(duration);
        int randomMessage = Random.Shared.Next(_startMessages.Count);
        string _message = _startMessages[randomMessage];
        Console.WriteLine($"\n{_message}");
        Thread.Sleep(2000);
        while (_startTime < _endTime)
        {
            int randomQuestion = Random.Shared.Next(_questions.Count);
            string _question = _questions[randomQuestion];
            Console.WriteLine(_question);
            _questions.RemoveAt(randomQuestion);
            ShowSpinner();
            ShowSpinner();
            ShowSpinner();
            ShowSpinner();
            _startTime = DateTime.Now;
        }
        _questions = ["Why was this experience meaningful to you?", "Have you ever done anything like this before?", "How did you get started?", "How did you feel when it was complete?", "What made this time different than other times when you were not as successful?", "What is your favorite thing about this experience?", "What could you learn from this experience that applies to other situations?", "What did you learn about yourself through this experience?", "How can you keep this experience in mind in the future?"];
        ShowEpilogue();
    }
}