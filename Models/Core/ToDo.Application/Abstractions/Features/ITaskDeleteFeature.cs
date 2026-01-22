using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using OperationResults;
using System.Threading.Tasks;

namespace ToDo.Application.Abstachens.Features
{
    public interface ITaskDeleteFeature
    {
        public Result Delet(Guid idTask);
    }

}
