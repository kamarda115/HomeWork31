namespace HomeWork31;

internal abstract class Program
{
    private static void Main()
    {
        var taskList = new TaskList();
        taskList.LoadTasksFromFile();

        while (true)
        {
            Console.WriteLine("Task Manager:");
            Console.WriteLine("1. Add Task");
            Console.WriteLine("2. View Tasks");
            Console.WriteLine("3. Modify Task");
            Console.WriteLine("4. Delete Task");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddTask(taskList);
                    break;
                case "2":
                    taskList.DisplayTasks();
                    break;
                case "3":
                    ModifyTask(taskList);
                    break;
                case "4":
                    DeleteTask(taskList);
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    private static void AddTask(TaskList taskList)
    {
        Console.Write("Enter task title: ");
        var title = Console.ReadLine();

        Console.Write("Enter task description: ");
        var description = Console.ReadLine();

        Console.Write("Enter due date (dd.MM.yyyy): ");
        DateTime dueDate;
        while (!DateTime.TryParse(Console.ReadLine(), out dueDate))
        {
            Console.Write("Invalid date. Enter due date (dd.MM.yyyy): ");
        }

        Console.Write("Enter priority (Low, Medium, High): ");
        TaskPriority priority;
        while (!Enum.TryParse(Console.ReadLine(), out priority))
        {
            Console.Write("Invalid priority. Enter priority (Low, Medium, High): ");
        }

        var task = new Task(title, description, dueDate, priority);
        taskList.AddTask(task);
        taskList.DisplayTasks();
    }

    private static void ModifyTask(TaskList taskList)
    {
        taskList.DisplayTasks();
        Console.Write("Enter task title to modify: ");
        var title = Console.ReadLine();
        var task = taskList.Tasks.FirstOrDefault(t => t.Title == title);

        if (task == null)
        {
            Console.WriteLine("Task not found.");
            return;
        }

        switch (task.State)
        {
            case TaskState.New:
                Console.WriteLine("1. Change description");
                Console.WriteLine("2. Mark as In Progress");
                Console.WriteLine("3. Delete Task");
                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.Write("Enter new description: ");
                        task.Description = Console.ReadLine();
                        break;
                    case "2":
                        task.State = TaskState.InProgress;
                        break;
                    case "3":
                        taskList.RemoveTask(task);
                        return;
                }
                break;
            case TaskState.InProgress:
                Console.WriteLine("1. Mark as Done");
                choice = Console.ReadLine();
                if (choice == "1")
                {
                    task.State = TaskState.Done;
                }
                break;
            case TaskState.Done:
                Console.WriteLine("Task is already done and cannot be modified.");
                break;
        }

        taskList.DisplayTasks();
    }

    private static void DeleteTask(TaskList taskList)
    {
        taskList.DisplayTasks();
        Console.Write("Enter task title to delete: ");
        var title = Console.ReadLine();
        var task = taskList.Tasks.FirstOrDefault(t => t.Title == title);

        if (task == null)
        {
            Console.WriteLine("Task not found.");
            return;
        }

        taskList.RemoveTask(task);
        taskList.DisplayTasks();
    }
}