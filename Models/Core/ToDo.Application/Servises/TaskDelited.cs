using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Application.Abstachens.Repositories;
using ToDo.Application.Abstachens.Services;
using ToDo.Domain.Entity;

namespace ToDo.Application.Servises
{
    public class TaskDelited : ITaskDelited
    {
        private readonly ITaskRepositori _taskRepositori;
        private readonly IUnitOfWork _unitOfWork;
        public TaskDelited(ITaskRepositori taskRepositori, IUnitOfWork unitOfWork)
        {
            _taskRepositori = taskRepositori;
            _unitOfWork = unitOfWork;
        }
        public void Delit(Guid idTask)
        {
            TaskEntity taskEntity = _taskRepositori.GetTask(idTask);
            _taskRepositori.Delete(taskEntity);

            _unitOfWork.Save();
        }
    }
}
