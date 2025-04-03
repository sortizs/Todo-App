using todoApp.Library.Application.Interfaces;
using todoApp.Library.Domain.Entities;

namespace todoApp.Library.Application.Builders
{
    public class TaskBuilder : ITaskBuilder
    {
        private string _description = string.Empty;
        private int _priority = 1;

        public ITaskBuilder SetDescription(string description)
        {
            _description = description;
            return this;
        }

        public ITaskBuilder SetPriority(int priority)
        {
            _priority = priority;
            return this;
        }

        public TaskItem Build()
        {
            return new TaskItem(_description, _priority);
        }
    }
}
