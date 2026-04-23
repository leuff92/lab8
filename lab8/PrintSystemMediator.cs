namespace lab8;

public class PrintSystemMediator : IMediator
{
    private Printer printer;
    private PrintQueue queue;
    private Logger logger;

    public PrintSystemMediator(Printer p, PrintQueue q, Logger l)
    {
        printer = p;
        queue = q;
        logger = l;

        printer.SetMediator(this);
        queue.SetMediator(this);
        logger.SetMediator(this);
    }

    public void Notify(Colleague sender, string ev, Document? doc = null)
    {
        switch (ev)
        {
            case "DispatcherAddDocument":
                doc!.SetMediator(this);
                doc.AddToQueue();
                break;

            case "AddToQueue":
                queue.EnqueueItem(doc!);
                break;

            case "Enqueued":
                logger.Log($"Добавлен: {doc!.Title}");
                break;

            case "ProcessQueue":
                if (queue.IsEmpty)
                {
                    logger.Log("Очередь пуста");
                    return;
                }

                var d = queue.DequeueItem();
                d.SetMediator(this);

                logger.Log($"Печать: {d.Title}");
                d.Print();
                break;

            case "RequestPrint":
                doc!.SetState(new PrintingState());
                printer.StartPrint(doc);
                break;

            case "PrintSuccess":
                doc!.CompletePrinting();
                logger.Log($"Успешно: {doc.Title}");
                break;

            case "PrintFailed":
                doc!.FailPrinting();
                logger.Log($"Ошибка: {doc.Title}");
                break;
        }
    }
}