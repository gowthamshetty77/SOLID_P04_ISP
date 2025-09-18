namespace P04_ISP.ISP_Problem
{
    public class  ISP_Problem_Main
    {
        public static void ISP_Problem_MainMethod()
        {
            IMultiFunctionPrinter printer = new SimplePrinter();
            printer.Print("Invoice.pdf");

            // At runtime, scanning will throw an exception
            printer.Scan("Invoice.pdf");
        }
    }
}
