using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UML2Aksel1.Exceptions
{
    public class TooHighDiscountException : Exception
    {

        public TooHighDiscountException(int discount)
            : base ($"{discount} is not between 1-25")
        {
        
        }
        


    }
}