namespace lab8;

public class Logger : Colleague
{
    public void Log(string message)
    {
        Console.WriteLine("[LOG] " + message);
    }
}