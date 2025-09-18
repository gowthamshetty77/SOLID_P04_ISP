using System;

namespace P04_ISP.ISP_Solution
{
    // Scanner-only device → Only scans
    public class StandaloneScanner : IScanner
    {
        public void Scan(string content)
        {
            Console.WriteLine($"Scanning: {content}");
        }
    }
}
