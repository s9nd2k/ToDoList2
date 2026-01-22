using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OperationResults;
using ToDo.Application.Features;

namespace ToDo.Application.Abstractions.Features
{
    public interface ITaskUpdateFeature
    {
        public Result ReWriteTask(Guid idTask, string title, string description, long? deadline);
    }
}
