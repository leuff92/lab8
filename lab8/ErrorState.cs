namespace lab8;

public class ErrorState : IDocumentState
{
    public string Name => "Error";

    public void Print(Document document)
    {
        Console.WriteLine("[FSM] Сначала Reset.");
    }

    public void AddToQueue(Document document)
    {
        Console.WriteLine("[FSM] Сначала Reset.");
    }

    public void CompletePrinting(Document document)
    {
        Console.WriteLine("[FSM] Нельзя завершить.");
    }

    public void FailPrinting(Document document)
    {
        Console.WriteLine("[FSM] Уже ошибка.");
    }

    public void Reset(Document document)
    {
        document.SetState(new NewState());
        Console.WriteLine("[FSM] Сброшен в New.");
    }
}