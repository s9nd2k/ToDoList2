using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using ToDo.Domain.Entity;

namespace ToDo.Application.Abstachens.Services
{
    public interface ITaskUpdate
    {
        void RewriteDescription(Guid idTask, string description);
        void RewriteTitle(Guid idTask, string title);

        void ReWriteTask(Guid idTask,string title,string description,long? deadline);
    }
}
