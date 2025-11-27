using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UML2Aksel1.Data;
using UML2Aksel1.Exceptions;
using UML2Aksel1.Interfaces;
using UML2Aksel1.Models;

namespace UML2Aksel1.Services
{
    public class CustomerRepository : ICustomerRepository
    {
        private Dictionary<string, Customer> _customers;

        public CustomerRepository()
        {
            _customers = new Dictionary<string, Customer>();
            _customers = MockData.CustomerData;
        }

        

            public int Count
        {
            get { return _customers.Count; }
        }
        public List<Customer> GetAll()
        {
            return _customers.Values.ToList();
        }

        public void AddCustomer(Customer customer)
        {
            if (_customers.ContainsKey(customer.Mobile))
            {
                throw new CustomerMobileNumberExist(customer.Mobile);
            }
            _customers.Add(customer.Mobile, customer);
        }
        public Customer GetCustomerByMobile(string mobile)
        {
            if(_customers.ContainsKey(mobile))
            {
                return _customers[mobile];
            }
            return null;
        }
        
        public void RemoveCustomer(string mobile)
        {
            if (_customers.ContainsKey(mobile))
            {
                _customers.Remove(mobile);
            }

        }
        public void PrintAllCustomers()
        {
            foreach (var customer in _customers.Values)
            {
                Console.WriteLine(customer);
            }
        }
        
        public List<Customer> GetClubMembers()
        {
            List<Customer> clubMembers = new List<Customer>();
            foreach (var customer in _customers.Values)
            {
                if (customer.ClubMember)
                {
                    clubMembers.Add(customer);
                }
                else
                {
                    Console.WriteLine($"No club members");
                }
            }
           return clubMembers;
        }
        //Der skal laves en metode der kan finde alle kunder fra Roskilde

        public List<Customer> GetAddress(string address)
        {
            List<Customer> customerCheck = new List<Customer>();
            foreach (var customer in _customers.Values)
            {
                if (customer.Address == address)
                {
                    customerCheck.Add(customer);
                }
            }
            return customerCheck;

        }
    }
}
