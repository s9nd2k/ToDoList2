using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using DDD.Repositories;
using ToDo.Application.Abstachens.Provides;
using ToDo.Application.Abstachens.Repositories;
using ToDo.Application.Abstachens.Services;
using ToDo.Domain.Entity;

namespace ToDo.Application.Servises
{
    public class TaskCreationService : ITaskCreationService
    {
        private readonly ITimeProvider _timeProvider;
        private readonly ITaskRepositori _taskRepositori;
        private readonly IUnitOfWork _unitOfWork;

        public TaskCreationService(ITimeProvider timeprovider,ITaskRepositori taskRepositori,IUnitOfWork unitOfWork) 
        {
            _timeProvider = timeprovider;
            _taskRepositori = taskRepositori;
            _unitOfWork = unitOfWork;
        }
        public void Create(string title, string description, long? deadline)
        {
            long CreatedAt = _timeProvider.NowUnx();
            TaskEntity newTask = TaskEntity.Create(title, description, CreatedAt, deadline);

            _taskRepositori.Add(newTask);
            _unitOfWork.Save();
        }
    }
}
