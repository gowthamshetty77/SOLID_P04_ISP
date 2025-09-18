using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P04_ISP.ISP_Problem
{
    // "Fat" interface with too many responsibilities 
    public interface IMultiFunctionPrinter
    {
        void Print(string content);
        void Scan(string content);
        void Fax(string content);
    }
}
