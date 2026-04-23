using lab8;

class Program
{
    static void Main()
    {
        var printer = new Printer();
        var queue = new PrintQueue();
        var logger = new Logger();
        var dispatcher = new Dispatcher();

        var mediator = new PrintSystemMediator(printer, queue, logger);
        dispatcher.SetMediator(mediator);

        var doc1 = new Document("Doc1");
        var doc2 = new Document("Doc2");
        var doc3 = new Document("Doc3");

        Console.WriteLine("Добавление документов:");
        dispatcher.AddDocument(doc1);
        dispatcher.AddDocument(doc2);
        dispatcher.AddDocument(doc3);

        Console.WriteLine("\nПечать 1:");
        dispatcher.ProcessQueue();

        Console.WriteLine("\nОшибка на 2:");
        printer.SimulateFailure = true;
        dispatcher.ProcessQueue();

        Console.WriteLine("\nПовтор doc2:");
        doc2.Reset();
        dispatcher.AddDocument(doc2);

        dispatcher.ProcessQueue();
        dispatcher.ProcessQueue();

        Console.WriteLine("\nИтог:");
        Console.WriteLine(doc1);
        Console.WriteLine(doc2);
        Console.WriteLine(doc3);

        Console.ReadKey();
    }
}