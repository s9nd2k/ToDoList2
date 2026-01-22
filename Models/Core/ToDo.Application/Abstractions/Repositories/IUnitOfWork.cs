using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDo.Application.Abstachens.Repositories
{
    public interface IUnitOfWork
    {
        void Save();
    }
}
