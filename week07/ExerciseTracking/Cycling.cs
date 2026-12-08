public class Cycling:Activity
{
    public Cycling(string date, string activityType, int time, float distance, float speed, float pace):base(date, activityType, time,  distance,  speed,  pace)
    {
        
    }

    public override float GetSpeed()
    {
        return GetDistance() / GetTime();
    }

    public override float GetPace()
    {
         return GetTime() / GetDistance();
    }

}