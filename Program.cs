using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solid_princliples__only_Class
{
    class Reports
    {
        public void getReports()
        {
            Console.WriteLine("Getting reports");
        }
        public void printReports()
        {
            Console.WriteLine("Saving reports");
        }
        public void billReports()
        {
            Console.WriteLine("Deleting reports");
        }
    }
    class getReports
    {
        public void getReportss()
        {
            Console.WriteLine("Print get reports");
        }

    }
    class printReports
    {
        public void billReportss()
        {
            Console.WriteLine("print  save reports");
        }
        public void PDFReports()
        {
            Console.WriteLine("PDF reports");
        }
        public void msoffice()
        {
            Console.WriteLine("MS office");
        }
    }
    class billReports
    {
        public void billReport()
        {
            Console.WriteLine("bill reports");
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Reports reports = new Reports();
            reports.getReports();
            reports.printReports();
            reports.billReports();
          
                Console.ReadLine();
        }
    }
}
