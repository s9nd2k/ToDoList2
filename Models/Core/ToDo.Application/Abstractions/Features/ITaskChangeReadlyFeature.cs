using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OperationResults;

namespace ToDo.Application.Abstractions.Features
{
    public interface ITaskChangeReadlyFeature
    {
        public Result ChangeReadlyFeature(Guid idTask, bool Complited);
    }
}
