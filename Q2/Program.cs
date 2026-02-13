namespace Q2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double total = 0;
            Console.Write("Enter age: ");
            int age = int.Parse(Console.ReadLine());
            Console.Write("Enter day: ");
            int day = int.Parse(Console.ReadLine());
            Console.Write("Enter age: ");
            string std = Console.ReadLine();

            if (age < 5) total = 0;
            else if(age>=5&&age<12) total = 30;
            else if(age>=13&&age<59) total = 50;
            else  total = 25;

            if (age > 5&&(day == 6 || day == 7) ) total += 10;

            if(std == "yes") total -= 0.2*total;



            


        }
    }
}
