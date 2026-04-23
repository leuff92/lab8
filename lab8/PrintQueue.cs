using System.Collections.Generic;

namespace lab8;

public class PrintQueue : Colleague
{
    private Queue<Document> queue = new();

    public bool IsEmpty => queue.Count == 0;

    public void EnqueueItem(Document doc)
    {
        queue.Enqueue(doc);
        Mediator?.Notify(this, "Enqueued", doc);
    }

    public Document DequeueItem()
    {
        return queue.Dequeue();
    }
}