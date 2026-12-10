using System.IO;
using System.Net;

public abstract class Goal
{
    protected string _shortName;
    protected string _desc;
    protected int _points;
    protected Goal(string shortName, string desc, int points)
    {
        _shortName = shortName;
        _desc = desc;
        _points = points;
    }

    public abstract string GetDetailsString();
    public abstract int RecordEvent();
    public abstract bool IsComplete();
    public abstract string GetStringRepresentation();

    public virtual void Display()
    {
        string status;
        if (IsComplete() == true)
        {
            status = "X";
        }
        else
        {
            status = " ";
        }
        Console.WriteLine($"[{status}] {GetDetailsString()}");
    }
}

public class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string shortName, string desc, int points, bool isComplete = false) : base(shortName, desc, points)
    {
        _isComplete = isComplete;
    }

    public override string GetDetailsString() => $"{_shortName} ({_desc})";

    public override int RecordEvent()
    {
        if (_isComplete) return 0;
        _isComplete = true;
        return _points;
    }

    public override bool IsComplete() => _isComplete;

    public override string GetStringRepresentation() =>
        $"SimpleGoal|{_shortName}~{_desc}~{_points}~{_isComplete}";
}

public class EternalGoal : Goal
{
    public EternalGoal(string shortName, string description, int points)
        : base(shortName, description, points) { }

    public override string GetDetailsString() => $"{_shortName} ({_desc})";
    public override int RecordEvent()
    {
        return _points;
    }
    public override bool IsComplete()
    {
        return false;
    }

    public override string GetStringRepresentation() =>
        $"EternalGoal|{_shortName}~{_desc}~{_points}";
}

public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string shortName, string desc, int points, int target, int bonus, int amountCompleted = 0) : base(shortName, desc, points)
    {
        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;
    }

    public override string GetDetailsString()
    {
        return $"{_shortName} ({_desc}) -- Completed {_amountCompleted}/{_target} times";
    }
    public override int RecordEvent()
    {
        _amountCompleted += 1;
        int earned = _points;
        if (_amountCompleted == _target) 
        {
            earned += _bonus;
        }
        return earned;
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _target;        
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal|{_shortName}~{_desc}~{_points}~{_bonus}~{_amountCompleted}~{_target}";
    }
}

