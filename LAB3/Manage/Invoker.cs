namespace LAB3.Manage;

public class Invoker
{
    private List<Icommand> commands;
    private List<String> args;
    public Invoker()
    {
        commands = new List<Icommand>();
        args = new List<String>();
    }

    public void AddCommand(Icommand command, string args)
    {
        commands.Add(command);
        this.args.Add(args);
    }

    public void Run()
    {
        for (int i = 0; i < commands.Count; i++)
        {
            commands[i].Execute(args[i]);
        }
    }

    public void Clear()
    {
        commands.Clear();
        args.Clear();
    }
}