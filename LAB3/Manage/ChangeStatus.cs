using System.ComponentModel.Design;

namespace LAB3.Manage;
using LAB3.Task;
using LAB3.Observer;

public class ChangeStatus : Icommand
{
    //nameUser nameTask status? description?
    public void Execute(String args)
    {
        Data data = new Data();
        string[] words = args.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        User user = new User(words[0]);
        data.name = words[1];

        if (words[2] == "null")
        {
            data.status = null;
        }
        else if (words[2] == Status.notStarted.ToString())
        {
            data.status = Status.notStarted;
        }
        else if (words[2] == Status.progressing.ToString())
        {
            data.status = Status.progressing;
        }
        else
            data.status = Status.done;

        if (words[3] != "null")
        {
            data.description = string.Join(" ", words.Skip(3));
        }
        else
        {
            data.description = null;
        }
        
        //Ищу таску
        IownObservable? task = TaskManager.list.Find(n =>
        {
            if (n is Task _n)
            {
                if (_n.GetData().name == data.name && _n.HasUser(user))
                    return true;
                return false;
            }

            return false;
        });
        
        if (task != null && task is Task tk)
        {
            Data old = tk.GetData();
            tk.ChangeData(data);
            data = old;
            
            tk.NotifyObservers(data);
        }
        
    }
}