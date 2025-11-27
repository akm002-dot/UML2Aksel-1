using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UML2Aksel1.Interfaces;
using UML2Aksel1.Models;
using UML2Aksel1.Services;

namespace ConsoleMenu.Controllers.Customers
{
    public class AddCustomerController
    {
        ICustomerRepository _customerRepository;
     

        public Customer Customer { get; set; }

        public AddCustomerController(string name, string mobile, string address, bool clubMember, ICustomerRepository customerRepository)
        {
            Customer = new VIPCustomer(name, mobile, address);
            Customer.ClubMember = clubMember;
            _customerRepository = customerRepository;
        }

      

        public void AddCustomer()
        {
            _customerRepository.AddCustomer(Customer);
        }


    }

}
