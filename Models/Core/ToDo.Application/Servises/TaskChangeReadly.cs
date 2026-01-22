using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Application.Abstachens.Repositories;
using ToDo.Application.Abstractions.Services;
using ToDo.Application.Exceptions;
using ToDo.Domain.Entity;

namespace ToDo.Application.Servises
{
    public class TaskChangeReadly : ITaskChangeReadly
    {
        private readonly ITaskRepositori _taskRepositori;
        private readonly IUnitOfWork _unitOfWork;
        public TaskChangeReadly(ITaskRepositori repositori, IUnitOfWork unitOfWork) {
            _taskRepositori = repositori;
            _unitOfWork = unitOfWork;
        }
        public void ChangeReadly(Guid idTask,bool Complited)
        {
            TaskEntity? task = _taskRepositori.GetTask(idTask);
            if (task == null) {
                throw new NotFoundApplicationException($"The task with id {idTask} was not found.");
            }
            task.ChangeIsComplited(Complited);

            _unitOfWork.Save();
        }
    }
}
