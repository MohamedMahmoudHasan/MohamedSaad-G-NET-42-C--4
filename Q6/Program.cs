namespace Q6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] scores = { 85, 42, 91, 67, 55, 78, 39, 88, 72, 95, 60, 48 };

            int sum = 0 , count = 0;

            int gradeF =0 , gradeD = 0, gradeC = 0, gradeB = 0, gradeA = 0;

            foreach (var item in scores)
            {
                if (item < 50) Console.WriteLine(item);
            }
            Console.WriteLine();
            foreach (var item in scores)
            {
                if (item > 90)
                {
                    Console.WriteLine(item);
                    break;
                }

            }

            Console.WriteLine();

            foreach (var item in scores)
            {
                if (item > 40)
                {
                    sum += item;
                    count++;
                }

            }

            foreach (var item in scores)
            {
                if (item < 60) gradeF++;
                else if (item < 70) gradeD++;
                else if (item < 80) gradeC++;
                else if (item < 90) gradeB++;
                else if (item < 100) gradeA++;
            }

            Console.WriteLine($"gradeA = {gradeA}");
            Console.WriteLine($"gradeB = {gradeB}");
            Console.WriteLine($"gradeC = {gradeC}");
            Console.WriteLine($"gradeD = {gradeD}");
            Console.WriteLine($"gradeF = {gradeF}");



        }
    }
}
