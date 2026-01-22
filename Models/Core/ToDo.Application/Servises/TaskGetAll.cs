using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Application.Abstachens.Repositories;
using ToDo.Application.Abstachens.Services;
using ToDo.Application.Dtos;
using ToDo.Domain.Entity;

namespace ToDo.Application.Servises
{
    public class TaskGetAll : ITaskGetAll
    {
        private readonly ITaskRepositori _taskRepositori;
        private readonly IUnitOfWork _unitOfWork;
        public TaskGetAll(ITaskRepositori taskRepositori, IUnitOfWork unitOfWork)
        {
            _taskRepositori = taskRepositori;
            _unitOfWork = unitOfWork;
        }
        public IReadOnlyCollection<TaskDto> AllTask()
        {
            IReadOnlyCollection<TaskEntity> Entity = _taskRepositori.AllTask();

            return Entity.Select(x => new TaskDto(x.Id, x.Title, x.Description, x.Deadline, x.CreatedAt,x.Completed))
                         .ToArray();
        }

        
    }
}
