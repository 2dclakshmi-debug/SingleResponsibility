using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingleResponsibility
{
    class reports
    {
        public void GetReports()
        {
            Console.WriteLine("getting the records");  
        }
        public void PrintReports()
        {
            Console.WriteLine("Printing the records");
        }
        public void BillReports()
        {
            Console.WriteLine("Billing the Reports");
        }
    }
    class GetReports
    {
        public void gettingReports()
        {
            Console.WriteLine("getting the reports");
        }
    }
    class Printing
    {
        public void printingReports()
        {
            Console.WriteLine("printing the records");
        }
        public void xmlprint()
        {
            Console.WriteLine("printing xmlreports");
        }
        public void additionalPrnts()
        {
            Console.WriteLine("additional prints are printing");  
        }
    }
    class Bills
    {
        public void billingReports()
        {
            Console.WriteLine("billing the reports");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            reports r=new reports();
            r.PrintReports();
            r.GetReports();
            r.BillReports();
        }
    }
}
