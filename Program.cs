using System.Text.Json;


//List<string> tasks = new List<string>();
bool running = true;
Todolist todolist = new Todolist();

static void ShowTasks(List<string> taskList)
{
    for (int i = 0; i < taskList.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {taskList[i]}");
    }
}


while (running)
{
    Console.WriteLine("1) Add 2) Show 3) Complete 4) Remove 5)Quit");
    string choice = Console.ReadLine();
    if (choice == "1")
    {
        Console.Write("Task Title: ");
        string title= Console.ReadLine();
        //tasks.Add(Console.ReadLine());
        todolist.Add(title);
    }
    else if (choice == "2") todolist.Show();
    else if (choice == "3")
    {
        Console.Write("Number to complete: ");
        int number = int.Parse(Console.ReadLine());
        todolist.Complete(number);
    }
    else if (choice == "4")
    {
        Console.Write("Task Title to remove: ");
        string title = Console.ReadLine() ?? "";
        todolist.Remove(title);
    }
    else if (choice == "5") running = false;
}
class Todoitem
{
    public string Title { get; set; } = "";
    public bool isDone { get; set; }
    public Todoitem() { }
    public Todoitem(string title)
    {
        Title=title;
        isDone = false;
    }

}

class Todolist
{
    List<Todoitem> items = new List<Todoitem>();

    public Todolist() 
    {
        LoadJson();
    }
    public void Add(string title)
    {
        items.Add(new Todoitem(title));
        SaveJSON();
    }
    public void Remove(string title)
    {
        int removed = items.RemoveAll(item =>item.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        SaveJSON();
    }
    public void Complete(int index)
    {
        items[index - 1].isDone = true;
        SaveJSON();
    }
    public void Show()
    {
        for (int i = 0; i < items.Count; i++)
        {
            Todoitem item = items[i];
            string status = item.isDone ? "[x]" : "[]";
            Console.WriteLine($"{i + 1}: {status} {item.Title}");
        }
    }

    void SaveJSON()
    {
        try
        {
            string json = JsonSerializer.Serialize(items);
            File.WriteAllText("todo.json", json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving tasks: {ex.Message}");
        }

    }
    void LoadJson()
    {
        try
        {
            if (!File.Exists("todo.json")) return;
            string text = File.ReadAllText("todo.json");
            var loaded = JsonSerializer.Deserialize<List<Todoitem>>(text);
            if (loaded != null)
            {
                items = loaded;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading tasks: {ex.Message}");
        }
    }
}
