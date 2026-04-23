namespace lab8;

public class Dispatcher : Colleague
{
    public void AddDocument(Document doc)
    {
        Mediator?.Notify(this, "DispatcherAddDocument", doc);
    }

    public void ProcessQueue()
    {
        Mediator?.Notify(this, "ProcessQueue");
    }
}