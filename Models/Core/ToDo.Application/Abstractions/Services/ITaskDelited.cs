using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Domain.Entity;

namespace ToDo.Application.Abstachens.Services
{
    public interface ITaskDelited
    {
        void Delit(Guid idTask);
    }
}
