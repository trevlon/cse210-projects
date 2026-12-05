public class CheckListGoal:Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public CheckListGoal(string shortName, string description, int points, int amountComplete, int target, int bonus):base(shortName, description, points)
    {
        _amountCompleted = amountComplete;
        _target = target;
        _bonus = bonus;
    }

    public override void RecordEvent()
    {
            if(_amountCompleted < _target)
            {
                _amountCompleted += 1;
            }
    }

    public override bool IsComplete()
    {
       return _amountCompleted >= _target;
    }

    public override string GetDetailsString()
    {
        return $"{base.GetDetailsString()} --Currently {_amountCompleted}/{_target}";
    }

    public override string GetStringRepresentation()
    {
        if(_amountCompleted < _target)
        {
           return $"CheckListGoal: [] {base.GetDetailsString()}, --Currently completed: {_amountCompleted}/{_target}";
        }
        else
        {
            return $"CheckListGoal: [x] {base.GetDetailsString()}, --Currently completed: {_amountCompleted}/{_target}";
        }
    }

    public int GetBonus()
    {
        return _bonus;
    }
    
}