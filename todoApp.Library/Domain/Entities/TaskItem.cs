namespace todoApp.Library.Domain.Entities
{
    public class TaskItem
    {
        public string Description { get; }
        public int Priority { get; }

        public TaskItem(string description, int priority)
        {
            Description = description;
            Priority = priority;
        }
    }
}
