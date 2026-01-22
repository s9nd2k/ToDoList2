using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Application.Dtos;
using ToDo.Domain.Entity;

namespace ToDo.Application.Abstachens.Services
{
    public interface ITaskGetAll
    {
        public IReadOnlyCollection<TaskDto> AllTask();
    }
}
