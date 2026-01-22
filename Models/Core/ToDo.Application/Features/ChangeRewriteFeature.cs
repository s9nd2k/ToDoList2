using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OperationResults;
using ToDo.Application.Abstractions.Features;
using ToDo.Application.Abstractions.Services;

namespace ToDo.Application.Features
{
    public class ChangeRewriteFeature : ITaskChangeReadlyFeature
    {
        public readonly ITaskChangeReadly _taskChangeReadly;
        public ChangeRewriteFeature(ITaskChangeReadly taskChangeReadly) 
        {
            _taskChangeReadly = taskChangeReadly;
        
        }

        public Result ChangeReadlyFeature(Guid idTask, bool Complited)
        {
            try
            {
                _taskChangeReadly.ChangeReadly(idTask, Complited);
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
