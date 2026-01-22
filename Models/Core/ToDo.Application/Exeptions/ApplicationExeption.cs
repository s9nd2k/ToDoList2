using OperationResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDo.Application.Exceptions
{
    public abstract class ApplicationException : ResultExeption
    {
        public ApplicationException(int type, string message)
            : base(type, message)
        {
        }
    }
}