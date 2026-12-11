using System;
using System.Collections.Generic;
using System.Text;

namespace ProductAPP.Exceptions
{
    internal class DataAccessException:Exception
    {
        public DataAccessException(
       string message,
       Exception innerException)
       : base(message, innerException)
        {
        }
    }
}
