using todoApp.Library.Domain.Entities;

namespace todoApp.Library.Application.Interfaces
{
    public interface ITaskFactory
    {
        TaskItem CreateTask(string description, int priority);
    }
}
