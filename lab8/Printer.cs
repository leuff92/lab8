namespace lab8;

public class Printer : Colleague
{
    public bool SimulateFailure { get; set; }

    public void StartPrint(Document document)
    {
        Console.WriteLine($"[Printer] Печать '{document.Title}'");

        if (SimulateFailure)
        {
            SimulateFailure = false;
            Mediator?.Notify(this, "PrintFailed", document);
        }
        else
        {
            Mediator?.Notify(this, "PrintSuccess", document);
        }
    }
}