using System;
using Microsoft.AspNetCore.Mvc;
using todoApp.Library.Application.Interfaces;
using todoApp.Library.Domain.Entities;

namespace todoApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private static readonly List<TaskItem> _tasks = new();
        private readonly ITaskFactory _taskFactory;

        public TasksController(ITaskFactory taskFactory)
        {
            _taskFactory = taskFactory ?? throw new ArgumentNullException(nameof(taskFactory));
        }

        [HttpGet]
        public ActionResult<IEnumerable<string>> Get() => Ok(_tasks);

        [HttpPost]
        public ActionResult Add([FromBody] TaskItem taskItem)
        {
            var task = _taskFactory.CreateTask(taskItem.Description, taskItem.Priority);
            _tasks.Add(task);
            return Ok("Task added successfully");
        }

        [HttpGet("{id}")]
        public ActionResult<string> GetById(int id)
        {
            if (id < 0 || id >= _tasks.Count)
            {
                return NotFound("Task not found");
            }

            return Ok(_tasks[id]);
        }
    }
}