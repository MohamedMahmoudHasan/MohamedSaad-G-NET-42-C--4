using System.Diagnostics;
using System.Text;

namespace Q1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StringBuilder productListSb = new StringBuilder();//mutable
            Stopwatch sw = new Stopwatch();
            sw.Start();
            string productList = "";//immutable
            for (int i = 1; i <= 5000; i++)
            {
                productList += "PROD-" + i + ",";
            }
            sw.Stop();
            Console.WriteLine(sw.ElapsedMilliseconds);

            sw.Reset();

            sw.Start();
            for (int i = 1; i <= 5000; i++)
            {
                productListSb.Append($"PROD-{i},") ;
            }
            sw.Stop();
            Console.WriteLine(sw.ElapsedMilliseconds);

        }
    }
}
