using OperationResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDo.Application.Exceptions
{
    public class NotFoundApplicationException : ApplicationException
    {
        public NotFoundApplicationException(string message)
            : base(ResultErrorTypes.NotFound, message)
        {
        }
    }
}