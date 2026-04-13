namespace LAB3.Task;
using LAB3.Observer;

public interface IownObservable
{
    public void AddObserver(IownObserver observer);
    public void RmObserver(IownObserver observer);
    public void NotifyObservers(Data old);
}