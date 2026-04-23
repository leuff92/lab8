namespace lab8;

public class PrintingState : IDocumentState
{
    public string Name => "Printing";

    public void Print(Document document)
    {
        Console.WriteLine("[FSM] Уже печатается.");
    }

    public void AddToQueue(Document document)
    {
        Console.WriteLine("[FSM] Нельзя добавить в очередь.");
    }

    public void CompletePrinting(Document document)
    {
        document.SetState(new DoneState());
        Console.WriteLine("[FSM] Печать завершена.");
    }

    public void FailPrinting(Document document)
    {
        document.SetState(new ErrorState());
        Console.WriteLine("[FSM] Ошибка печати.");
    }

    public void Reset(Document document)
    {
        Console.WriteLine("[FSM] Нельзя сбросить.");
    }
}