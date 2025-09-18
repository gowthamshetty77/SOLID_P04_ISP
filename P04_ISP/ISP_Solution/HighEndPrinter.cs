using System;

namespace P04_ISP.ISP_Solution
{
    // High-end printer → Supports all features
    public class HighEndPrinter : IPrinter, IScanner, IFax
    {
        public void Print(string content)
        {
            Console.WriteLine($"Printing: {content}");
        }

        public void Scan(string content)
        {
            Console.WriteLine($"Scanning: {content}");
        }

        public void Fax(string content)
        {
            Console.WriteLine($"Faxing: {content}");
        }
    }
}
