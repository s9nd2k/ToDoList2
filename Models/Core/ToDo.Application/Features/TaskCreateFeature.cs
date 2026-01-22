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
    public class TaskCreateFeature : ITaskCreateFeature
    {
        private readonly ITaskCreationService _taskCreationService;
        public TaskCreateFeature(ITaskCreationService taskCreationService)
        {
            _taskCreationService = taskCreationService;
        }
        public Result Create(string title, string description, long? deadLine)
        {
            try
            {
                _taskCreationService.Create(title, description, deadLine);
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
