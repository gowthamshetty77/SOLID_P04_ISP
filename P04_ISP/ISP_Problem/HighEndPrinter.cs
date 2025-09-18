using System;

namespace P04_ISP.ISP_Problem
{
    // High-end printer → Implements all features
    public class HighEndPrinter : IMultiFunctionPrinter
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
