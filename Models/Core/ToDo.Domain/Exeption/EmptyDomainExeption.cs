using OperationResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDo.Domain.Exeption
{
    public class EmptyDomainExeption : DomainExeption
    {
        public EmptyDomainExeption(string message) : base(ResultErrorTypes.NullOrEmpty, message)
        {
        }
    }
}
