using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UML2Aksel1.Models;
using UML2Aksel1.Services;

namespace UML2Aksel1.Exceptions
{
    public class CustomerMobileNumberExist : Exception
    {
        public CustomerMobileNumberExist(string mobile)
            : base($"Mobile number {mobile} already exists.")
        {
        }
    }
}