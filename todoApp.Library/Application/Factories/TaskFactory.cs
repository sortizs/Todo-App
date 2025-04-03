using todoApp.Library.Application.Interfaces;
using todoApp.Library.Domain.Entities;

namespace todoApp.Library.Application.Factories
{
    public class TaskFactory : ITaskFactory
    {
        private readonly ITaskBuilder _taskBuilder;

        public TaskFactory(ITaskBuilder taskBuilder)
        {
            _taskBuilder = taskBuilder;
        }

        public TaskItem CreateTask(string description, int priority)
        {
            return _taskBuilder.SetDescription(description).SetPriority(priority).Build();
        }
    }
}
