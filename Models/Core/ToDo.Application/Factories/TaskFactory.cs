using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Application.Abstachens.Factories;
using ToDo.Domain.Entity;

namespace ToDo.Application.Factories
{
    public class TaskFactory : ITaskFactory
    {
        public TaskEntity Create(string title, string description, long createdAt, long? deadLine, bool isComplited)
        {
            Guid id = Guid.NewGuid();

            return new TaskEntity(id, title, description, createdAt, deadLine, isComplited);
        }
    }
}
