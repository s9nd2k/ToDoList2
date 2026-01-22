using System;
using System.Collections.Generic;
using System.Text;

namespace OperationResults
{
    public abstract class ResultExeption : Exception
    {
        protected ResultExeption(int type,string message):base(message) 
        {

            Type = type;        
        }
        public int Type { get; }
        public Result GetREsult()
        {
            return Result.Failure(new ResultError(Type, Message));
        }

        public Result<T> GetResult<T>()
        {
            return Result<T>.Failure(new ResultError(Type, Message));
        }
    }
}
