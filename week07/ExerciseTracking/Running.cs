public class Running:Activity
{
    public Running(string date, string activityType, int time, float distance, float speed, float pace):base(date, activityType, time,  distance,  speed,  pace)
    {
        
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