using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OperationResults;
using ToDo.Application.Dtos;
using ToDo.Domain.Entity;

namespace ToDo.Application.Abstachens.Features
{
    public interface ITaskGetAllFeature
    {
        public Result<IReadOnlyCollection<TaskDto>> AllTask();
    }
}
