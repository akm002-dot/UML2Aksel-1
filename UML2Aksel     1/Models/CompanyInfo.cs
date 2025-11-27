using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UML2Aksel1.Models
{
    public class CompanyInfo
    {
        public string Vat {  get; set; }   

        public string Cvr {  get; set; }
        public string Name { get; set; }    

        public string ClubDiscount { get; set; }

        private static CompanyInfo _singleton;
        static CompanyInfo()
        {
            _singleton = new CompanyInfo();
        }

        public static CompanyInfo Instance
        {
            get { return _singleton; }
        }

        private CompanyInfo()
        { 
        Vat = "25%";
        Cvr = "235780927";
        Name = "Mamma Pizza";
        ClubDiscount = "15%";
        }
        

       
        public override string ToString()
        {
            return $"Vat: {Vat}. Cvr: {Cvr}. Name: {Name}. ClubDiscount: {ClubDiscount}.";
        }

    }
}
