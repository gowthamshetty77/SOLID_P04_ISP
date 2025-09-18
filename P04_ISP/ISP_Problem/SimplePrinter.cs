using System;

namespace P04_ISP.ISP_Problem
{
    // Simple printer → Doesn't support scan & fax
    public class SimplePrinter : IMultiFunctionPrinter
    {
        public void Print(string content)
        {
            Console.WriteLine($"Printing: {content}");
        }

        public void Scan(string content)
        {
            // Forced to implement — violates ISP
            throw new NotImplementedException("Simple printer cannot scan!");
        }

        public void Fax(string content)
        {
            // Forced to implement — violates ISP
            throw new NotImplementedException("Simple printer cannot fax!");
        }
    }
}
