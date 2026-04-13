using System.Text;
using LAB3.Task;

namespace LAB3.Manage;

public interface Icommand
{
    public void Execute(String args); 
}