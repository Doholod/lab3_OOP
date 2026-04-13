using LAB3.Manage;
using LAB3.Observer;
using LAB3.Task;
using Task = System.Threading.Tasks.Task;

class TaskManager
{
    static public List<IownObservable> list = new List<IownObservable>();
    private TaskManager(){}
    static void Main()
    {
        Invoker invoker = new Invoker();
        invoker.AddCommand(new AddTask(),"Poland Deadline notStarted I very want do this task");
        invoker.AddCommand(new ChangeStatus(), "Poland Deadline null Change Describe!!!");
        invoker.AddCommand(new AddTask(), "Russia Cookies progressing Wow I'm doing it right now!");
        invoker.AddCommand(new ChangeStatus(), "Russia Cookies done null");
        invoker.AddCommand(new RemoveTask(), "Poland Deadline"); 
        invoker.AddCommand(new RemoveTask(), "Russia Cookies");
        invoker.Run();
    }
}