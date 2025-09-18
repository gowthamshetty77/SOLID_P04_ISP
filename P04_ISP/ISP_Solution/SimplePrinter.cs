using System;

namespace P04_ISP.ISP_Solution
{
    // Simple printer → Only prints 
    public class SimplePrinter : IPrinter
    {
        public void Print(string content)
        {
            Console.WriteLine($"Printing: {content}");
        }
    }
}
