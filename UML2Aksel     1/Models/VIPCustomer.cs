using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UML2Aksel1.Exceptions;
using UML2Aksel1.Interfaces;

namespace UML2Aksel1.Models
{
    public class VIPCustomer : Customer
    {
        private int _discount;
        public int Discount
        {

            get
            { return _discount; }
            set
            {

                if (value >= 1 && value <= 25)
                {
                    _discount = value;

                }
                else
                {
                    throw new TooHighDiscountException(value);
                }  
            }
        }





        public VIPCustomer(string name, string mobile, string address, bool clubMember = false, int discount = 0) : base(name, mobile, address)
        {
            ClubMember = clubMember;
            Discount = discount;
        }
        public override string ToString()
        {
            return base.ToString() + $", Discount: {Discount}%";
        }
    }
}
