namespace lab8;

public class NewState : IDocumentState
{
    public string Name => "New";

    public void Print(Document document)
    {
        document.Mediator?.Notify(document, "RequestPrint", document);
    }

    public void AddToQueue(Document document)
    {
        document.Mediator?.Notify(document, "AddToQueue", document);
    }

    public void CompletePrinting(Document document)
    {
        Console.WriteLine("[FSM: New] Нельзя завершить печать.");
    }

    public void FailPrinting(Document document)
    {
        Console.WriteLine("[FSM: New] Ошибка невозможна.");
    }

    public void Reset(Document document)
    {
        Console.WriteLine("[FSM: New] Уже в начальном состоянии.");
    }
}