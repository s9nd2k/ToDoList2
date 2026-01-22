using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Domain.Entity;

namespace ToDo.Application.Abstachens.Factories
{
    public interface ITaskFactory
    {
        TaskEntity Create(string title, string description, long createdAt, long? deadLine, bool isComplited);
    }
}
