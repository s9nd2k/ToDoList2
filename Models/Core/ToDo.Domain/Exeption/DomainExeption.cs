using OperationResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDo.Domain.Exeption
{
    public class DomainExeption : ResultExeption
    {
        public DomainExeption(int type, string message) : base(type, message)
        {

        }
    }
}
