using System;
using System.Collections.Generic;
using System.Text;

namespace ProductAPP.Exceptions
{
    internal class ProductException:Exception
    {
        public ProductException(string message)
       : base(message)
        {
        }

        public ProductException(
            string message,
            Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
