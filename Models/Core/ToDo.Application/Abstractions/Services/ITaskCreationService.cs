using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDo.Application.Abstachens.Services
{
    public interface ITaskCreationService
    {
        void Create(string title,string description,long? deadline);

    }
}
