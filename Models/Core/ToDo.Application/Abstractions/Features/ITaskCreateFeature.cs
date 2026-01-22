using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OperationResults;

namespace ToDo.Application.Abstachens.Features
{
    public interface ITaskCreateFeature
    {
        Result Create(string title, string description, long? deadLine);

            
    }
}
