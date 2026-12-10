public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score;
    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"\nScore: {_score}");
    }
    public void ListGoalDetails()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.Write($"{i + 1}. ");
            _goals[i].Display();
        }
    }
    public void CreateGoal()
    {
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        Console.Write("Goal type: ");
        string type = Console.ReadLine();
        Console.Write("Short name: ");
        string name = Console.ReadLine();
        Console.Write("Description: ");
        string description = Console.ReadLine();
        Console.Write("Points: ");
        int points = int.Parse(Console.ReadLine());

        if (type == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (type == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (type == "3")
        {
            Console.Write("Target: ");
            int target = int.Parse(Console.ReadLine());
            Console.Write("Bonus: ");
            int bonus = int.Parse(Console.ReadLine());
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        else
        {
            Console.WriteLine("Invalid goal type. Please choose 1, 2, or 3.");
        }
    }
    public void RecordEvent()
    {
        ListGoalDetails();
        Console.Write("Which goal did you complete? ");
        if (int.TryParse(Console.ReadLine(), out int number) && number >= 1 && number <= _goals.Count)
        {
            int earned = _goals[number - 1].RecordEvent();
            _score += earned;
            Console.WriteLine($"You earned {earned} points!");
        }
        else Console.WriteLine("Invalid goal number.");
    }
    public void SaveGoals(string filename = "goals.txt")
    {
        using StreamWriter writer = new StreamWriter(filename);
        writer.WriteLine($"Score|{_score}");
        foreach (Goal goal in _goals) 
        {
            writer.WriteLine(goal.GetStringRepresentation());
        }
        Console.WriteLine("Goals saved");
    }
    public void LoadGoals(string filename = "goals.txt")
    {
        List<Goal> loadedGoals = new List<Goal>();
        int loadedScore = 0;

        using StreamReader reader = new StreamReader(filename);
        string line;
        while ((line = reader.ReadLine()) != null)
        {
            string[] record = line.Split('|', 2);
            string type = record[0];
            string[] data = record[1].Split('~');

            if (type == "Score")
            {
                loadedScore = int.Parse(data[0]);
            }
            else if (type == "SimpleGoal")
            {
                loadedGoals.Add(new SimpleGoal(data[0], data[1], int.Parse(data[2]), bool.Parse(data[3])));
            }
            else if (type == "EternalGoal")
            {
                loadedGoals.Add(new EternalGoal(data[0], data[1], int.Parse(data[2])));
            }
            else if (type == "ChecklistGoal")
            {
                loadedGoals.Add(new ChecklistGoal(data[0], data[1], int.Parse(data[2]), int.Parse(data[5]), int.Parse(data[3]), int.Parse(data[4])));
            }
        }

        _goals.Clear();
        _goals.AddRange(loadedGoals);
        _score = loadedScore;
        Console.WriteLine($"Loaded {_goals.Count} goals from {filename}.");
    }
}
