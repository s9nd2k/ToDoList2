using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Application.Abstachens.Repositories;
using ToDo.Domain.Entity;
using ToDoPersistence.Contexts;

namespace ToDoPersistence.Repositories
{
    public class TaskRepository : ITaskRepositori
    {
        private readonly ApplicationDbContext _context;
        public TaskRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public void Add(TaskEntity task)
        {
            _context.Tasks.Add(task);
        }
        public void Delete(TaskEntity Task)
        {
            _context.Tasks.Remove(Task);
        }
        public List<TaskEntity> AllTask()
        {
            return _context.Tasks.ToList();
        }

        public void ChangeComplited(TaskEntity Task)
        {
            _context.Tasks.Add(Task);
        }

        public TaskEntity? GetTask(Guid idTask)
        {
            return _context.Tasks.Find(idTask);
        }
    }
}
