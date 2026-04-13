namespace LAB3.Task;
using LAB3.Observer;

public class Task : IownObservable
{
    private Data data;
    private List<IownObserver> observers;

    public Task(Data data)
    {
        this.data.name = data.name;
        this.data.description = data.description;
        this.data.status = data.status;
        observers = new List<IownObserver>();
    }

    public void AddObserver(IownObserver observer)
    {
        observers.Add(observer);
    }
    
    public void NotifyObservers(Data old)
    {
        foreach (var observer in observers)
        {
            observer.update(old, data);
        }
    }
    public void RmObserver(IownObserver observer)
    {
        observers.Remove(observer);
    }

    public Data GetData()
    {
        return data;
    }

    public void ChangeData(Data data)
    {
        this.data = data;
    }

    public bool HasUser(User user)
    {
        foreach (var observer in observers)
        {
            if (observer is User us)
            {
                if (us.GetName() == user.GetName())
                {
                    return true;
                }
                else
                    return false;
            }
        }
        return false;
    }
}