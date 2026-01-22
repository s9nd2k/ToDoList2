using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OperationResults;
using ToDo.Application.Abstachens.Features;
using ToDo.Application.Abstachens.Services;
using ToDo.Application.Dtos;
using ToDo.Application.Servises;
using ToDo.Domain.Entity;

namespace ToDo.Application.Features
{
    public class TaskGetAllFeature : ITaskGetAllFeature
    {
        private readonly ITaskGetAll _taskGetAll;
        public TaskGetAllFeature(ITaskGetAll taskGetAll)
        {
            _taskGetAll = taskGetAll;
        }
        public Result<IReadOnlyCollection<TaskDto>> AllTask()
        {
            try
            {
                return Result<IReadOnlyCollection<TaskDto>>.Success(_taskGetAll.AllTask());
            }
            catch(ResultExeption ex)
            {
                return ex.GetResult<IReadOnlyCollection<TaskDto>>();
            }
            catch (Exception ex)
            {
                return Result<IReadOnlyCollection<TaskDto>>.Failure(new ResultError(ResultErrorTypes.InvalidOperation,ex.Message));
            }
        }
    }
}
