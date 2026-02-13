namespace Q4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int temp = 35;
            string weatherAdvice;

            weatherAdvice = temp < 0 ? "Freezing! Stay indoor." : temp < 15 ?  "Cold. Wear a jacket." : temp < 25 ?  "Pleasant weather." : temp < 35 ? "Warm. Stay hydrated." : "hot! Avoid sun ecposure";
            Console.WriteLine(weatherAdvice);
        }
    }
}
