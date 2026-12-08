public class Swimming:Activity
{
    private int _laps;

    public Swimming(string date, string activityType, int time, float distance, float speed, float pace, int laps):base(date, activityType, time,  distance,  speed,  pace)
    {
        _laps = laps;
    }

    public override float GetDistance()
    {
        return (_laps * 50) / 1000f;
    }

     public override float GetSpeed()
    {
        return GetDistance() / GetTime() * 60;
    }

    public override float GetPace()
    {
         return GetTime() / GetDistance();
    }

}