using Newtonsoft.Json;

namespace HomeWork31;

public class TaskList
{
    public List<Task> Tasks { get; private set; } = [];

    private void HighlightOverdueTasks()
    {
        foreach (var task in Tasks)
        {
            if (task.DueDate < DateTime.Now && task.State != TaskState.Done)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"{task.Title} (просрочено)");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine(task.Title);
            }
        }
    }

    public void AddTask(Task task)
    {
        Tasks.Add(task);
        SaveTasksToFile();
    }

    public void RemoveTask(Task task)
    {
        if (task.State == TaskState.New)
        {
            Tasks.Remove(task);
            SaveTasksToFile();
        }
        else
        {
            Console.WriteLine("Cannot remove task unless it is in the 'New' state.");
        }
    }

    public void LoadTasksFromFile()
    {
        if (File.Exists("tasks.json"))
        {
            var jsonData = File.ReadAllText("tasks.json");
            Tasks = JsonConvert.DeserializeObject<List<Task>>(jsonData) ?? [];
        }
        else
        {
            Console.WriteLine("No tasks found. Please create some tasks.");
        }
    }

    private void SaveTasksToFile()
    {
        var jsonData = JsonConvert.SerializeObject(Tasks, Formatting.Indented);
        File.WriteAllText("tasks.json", jsonData);
    }

    public void DisplayTasks()
    {
        Console.Clear();
        HighlightOverdueTasks();
        foreach (var task in Tasks)
        {
            if (task.DueDate < DateTime.Now && task.State != TaskState.Done)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"{task} - Просрочено");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine(task);
            }
        }
    }
}
