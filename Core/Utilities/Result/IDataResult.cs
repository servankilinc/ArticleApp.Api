using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.Result
{
    public interface IDataResult<out T>
    {
        T Data { get; }
        string? Message { get; set; }
        bool Success { get; set; }
    }
}
