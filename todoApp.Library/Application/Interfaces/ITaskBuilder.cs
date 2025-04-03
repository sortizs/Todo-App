using todoApp.Library.Domain.Entities;

namespace todoApp.Library.Application.Interfaces
{
    public interface ITaskBuilder
    {
        ITaskBuilder SetDescription(string description);
        ITaskBuilder SetPriority(int priority);
        TaskItem Build();
    }
}
