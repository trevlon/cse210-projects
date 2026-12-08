public class Activity
{
    private string _activityType;
    private string _date;
    private int _time;
    private float _distance;
    private float _speed;
    private float _pace;

    public Activity(string date, string activityType, int time, float distance, float speed, float pace)
    {
        _activityType = activityType;
        _date = date;
        _time = time;
        _distance = distance;
        _speed = speed;
        _pace = pace;
    }

    public virtual string GetActivity()
    {
        return _activityType;
    }

    public virtual string GetDate()
    {
        return _date;
    }

    public virtual int GetTime()
    {
        return _time;
    }

    public virtual float GetDistance()
    {
        return _distance;
    }

    public virtual float GetSpeed()
    {
        return 0;
    }

    public virtual float GetPace()
    {
        return 0;
    }

    public virtual void GetSummary()
    {
        Console.WriteLine($"{GetDate()} {GetActivity()} ({GetTime()} min) - Distance {GetDistance()} km, Speed {GetSpeed()} kph," + 
        $" Pace {GetPace()} min per km");
    }
}