namespace lab8;

public class DoneState : IDocumentState
{
    public string Name => "Done";

    public void Print(Document document)
    {
        Console.WriteLine("[FSM] Уже напечатан.");
    }

    public void AddToQueue(Document document)
    {
        Console.WriteLine("[FSM] Нельзя добавить.");
    }

    public void CompletePrinting(Document document)
    {
        Console.WriteLine("[FSM] Уже завершен.");
    }

    public void FailPrinting(Document document)
    {
        Console.WriteLine("[FSM] Ошибка невозможна.");
    }

    public void Reset(Document document)
    {
        Console.WriteLine("[FSM] Финальное состояние.");
    }
}