using P04_ISP.ISP_Problem;
using P04_ISP.ISP_Solution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HighEndPrinter = P04_ISP.ISP_Solution.HighEndPrinter;
using SimplePrinter = P04_ISP.ISP_Solution.SimplePrinter;

namespace P04_ISP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ISP Problem 
            //ISP_Problem_Main.ISP_Problem_MainMethod();

            // ISP Solution
            ISP_Solution_MainMethod();
        }

        public static void ISP_Solution_MainMethod()
        {
            // High-end printer: supports all features
            HighEndPrinter highEndPrinter = new HighEndPrinter();
            highEndPrinter.Print("Report.pdf");
            highEndPrinter.Scan("Report.pdf");
            highEndPrinter.Fax("Report.pdf");

            Console.WriteLine();

            //  Simple printer: only printing, no scanning or faxing
            IPrinter simplePrinter = new SimplePrinter();
            simplePrinter.Print("Invoice.pdf");

            Console.WriteLine();

            // Standalone scanner: only scans
            IScanner scanner = new StandaloneScanner();
            scanner.Scan("Document.pdf");
        }
    }
}
