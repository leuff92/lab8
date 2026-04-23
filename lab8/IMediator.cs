namespace lab8;

public interface IMediator
{
    void Notify(Colleague sender, string ev, Document? document = null);
}