using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Application.Abstachens.Repositories;
using ToDo.Application.Abstachens.Services;
using ToDo.Application.Exceptions;
using ToDo.Domain.Entity;

namespace ToDo.Application.Servises
{
    public class TaskDeletionService : ITaskDelited
    {
        private readonly ITaskRepositori _taskRepositori;
        private readonly IUnitOfWork _unitOfWork;
        public TaskDeletionService(ITaskRepositori taskRepositori, IUnitOfWork unitOfWork)
        {
            _taskRepositori = taskRepositori;
            _unitOfWork = unitOfWork;
        }
        public void Delit(Guid taskId)
        {
            TaskEntity taskEntity = _taskRepositori.GetTask(taskId);

            if (taskEntity != null) 
                throw new NotFoundApplicationException($"The task with id {taskId} was not found.");

            _taskRepositori.Delete(taskEntity);
            _unitOfWork.Save();
        }
    }
}
