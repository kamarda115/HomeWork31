namespace HomeWork31
{
    public class Task
    {
        private string Title { get; set; }
        public string Description { get; set; }
        private DateTime DueDate { get; set; }
        public DateTime CreationDate { get; }
        private TaskPriority Priority { get; set; }
        private TaskState State { get; set; }

        public Task(string title, string description, DateTime dueDate, TaskPriority priority)
        {
            Title = title;
            Description = description;
            DueDate = dueDate;
            CreationDate = DateTime.Now;
            Priority = priority;
            State = TaskState.New;
        }

        public override string ToString()
        {
            return $"{Title} ({Priority}) - Due: {DueDate.ToShortDateString()} - {State}";
        }
    }

    public enum TaskPriority
    {
        Low,
        Medium,
        High
    }

    public enum TaskState
    {
        New,
        InProgress,
        Done
    }
}