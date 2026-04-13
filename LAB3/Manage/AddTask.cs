namespace LAB3.Manage;
using LAB3.Task;
using LAB3.Observer;

public class AddTask : Icommand
{
    //userName taskName status decription
    public void Execute(String args)
    {
        Data data = new Data();
        string[] words = args.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        User user = new User(words[0]);
        data.name = words[1];
        
        if (words[2] == Status.notStarted.ToString())
        {
            data.status = Status.notStarted;
        }
        else if (words[2] == Status.progressing.ToString())
        {
            data.status = Status.progressing;
        }
        else
            data.status = Status.done;

        data.description = string.Join(" ", words.Skip(3));
        IownObservable task = new Task(data);
        task.AddObserver(user);
        TaskManager.list.Add(task);
        task.NotifyObservers(new Data());
    }
}