using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OperationResults;
using ToDo.Application.Abstachens.Services;
using ToDo.Application.Abstractions.Features;
using ToDo.Application.Servises;

namespace ToDo.Application.Features
{
    public class TaskUpdateFeature : ITaskUpdateFeature
    {
        public readonly ITaskUpdate _update;
        public TaskUpdateFeature(ITaskUpdate update) {
        _update = update;
        }
        public Result ReWriteTask(Guid idTask, string title, string description, long? deadline)
        {
            try
            {
                _update.ReWriteTask(idTask,title, description, deadline);
                return Result.Success();
            }
            catch (ResultExeption ex)
            {
                return ex.GetResult<Result>();
            }
            catch (Exception ex)
            {
                return Result.Failure(new ResultError(ResultErrorTypes.InvalidOperation, ex.Message));
            }
        }



        
    }
}
