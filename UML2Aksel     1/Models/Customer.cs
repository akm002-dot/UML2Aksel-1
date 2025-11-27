using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UML2Aksel1.Interfaces;

namespace UML2Aksel1.Models
{
    public class Customer : ICustomer
    {
        private static int _Counter = 0;

        public int Id { get; }
        public string Name { get; set; }
        public string Mobile { get; set; }
        public string Address { get; set; }
        public bool ClubMember { get; set; }

     
        public Customer(string name, string mobile, string address, bool clubMember = false)
        {
            _Counter++;
            Id = _Counter;
            Name = name;
            Mobile = mobile;
            Address = address;
            ClubMember = clubMember;                                                                                                                                                                                                                                   
        }

        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Mobile: {Mobile}, Address: {Address}, Club Member: {ClubMember}";
        }
    }
}
