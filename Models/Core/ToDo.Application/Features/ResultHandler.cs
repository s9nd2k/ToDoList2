using MediatR;
using OperationResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDo.Application.Features
{
    public abstract class ResultHandler<TRequest> : IRequestHandler<TRequest, Result>
        where TRequest : ResultReqest
    {
        public async Task<Result> Handle(TRequest request, CancellationToken cancellationToken)
        {
            try
            {
                await Handle(request);
                return Result.Success();
            }
            catch (ResultExeption exception)
            {
                return exception.GetREsult();
            }
        }

        public abstract Task Handle(TRequest request);
    }
}
