using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Domain.Entity;

namespace ToDo.Application.Abstachens.Repositories
{
    public interface ITaskRepositori
    {
        void Add(TaskEntity task);
        void Delete(TaskEntity Task);
        public List<TaskEntity> AllTask();
        TaskEntity? GetTask(Guid idTask);

    }
}
