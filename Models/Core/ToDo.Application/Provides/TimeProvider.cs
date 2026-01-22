using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Application.Abstachens.Provides;

namespace ToDo.Application.Provides
{
    public class TimeProvider : ITimeProvider
    {
        public DateTime NowDateTime()
        {
            return DateTime.UtcNow;
        }

        public long NowUnx()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }
    }
}
