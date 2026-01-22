using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OperationResults;
using ToDo.Application.Abstachens.Features;
using ToDo.Application.Abstachens.Services;

namespace ToDo.Application.Features
{
    public class TaskDeleteFeature : ITaskDeleteFeature
    {
        private readonly ITaskDelited _taskDelited;
        public TaskDeleteFeature(ITaskDelited TaskDelited)
        {
            _taskDelited = TaskDelited;
        }
        public Result Delet(Guid idTask)
        {
            try
            {
                _taskDelited.Delit(idTask);
                return Result.Success();
            }
            catch (ResultExeption ex)
            {
                return ex.GetResult<Result>();
            }
            catch (Exception ex)
            {
                return Result.Failure(new ResultError(ResultErrorTypes.InvalidOperation, "хз чо"));
            }
        }
    }
}
