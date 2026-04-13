namespace LAB3.Manage;
using LAB3.Task;
using LAB3.Observer;

public class RemoveTask : Icommand
{
    //nameUser and nameTask
    public void Execute(String args)
    {
        string[] words = args.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        User user = new User(words[0]);
        string name = words[1];
        
        //Ищу таску
        IownObservable? task = TaskManager.list.Find(n =>
        {
            if (n is Task _n)
            {
                if ((_n.GetData()).name == name && _n.HasUser(user))
                {
                    return true;
                }

                return false;
            }

            return false;
        });
        if (task != null)
        {
            if (task is Task tk)
            {
                Data old = tk.GetData();
                tk.ChangeData(new Data());
                tk.NotifyObservers(old);
                TaskManager.list.Remove(task);
            }
        }
    }
}