namespace LAB3.Observer;
using System.Runtime.CompilerServices;
using LAB3.Task;

public class User : IownObserver
{
    private string name;

    public User(string name)
    {
        this.name = name;
    }

    public void update(Object old, Object neuu)
    {
        Data? olde = ((Data)old).name == null ? null : (Data)old;
        Data? neuue = ((Data)neuu).name == null ? null : (Data)neuu;
        if (olde == null)
        {
            Console.WriteLine(
                $"-Создана задача:\nПользователь: {name}\nЗадача: {neuue?.name}\nСтатус: {neuue?.status}\nОписание: {neuue?.description}");
        }
        else if (neuue == null)
        {
            Console.WriteLine($"-Удалена задача:\nПользователь: {name}\nЗадача: {olde?.name}");
        }
        else
        {
            if (olde?.status != neuue?.status && neuue?.status != null)
            {
                Console.WriteLine($"-Статус задачи {neuue?.name} изменился\n с {olde?.status} на {neuue?.status}");
            }

            if (olde?.description != neuue?.description && neuue?.description != null)
            {
                Console.WriteLine($"-Описание задачи {neuue?.name} изменилось\nс {olde?.description} на {neuue?.description}");
            }
        }
    }

    public string GetName()
    {
        return name;
    }
}