namespace Q5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int tries = 0 , upper = 0 , digit = 0 , space = 0;
            
            

            do
            {
                upper = digit = space = 0 ; 
                Console.Write("Enter Password: ");
                string password = Console.ReadLine();

                if (password.Length < 8)
                {
                    Console.WriteLine($"Minimum 8 character\n");
                    tries++;
                    continue;
                }



                foreach (var item in password)
                {
                    if ((int)item>=65 && (int)item<=90) upper++;
                    else if((int)item >= 48 && (int)item <= 57) digit++;
                    else if((int)item == 32) space++;
                }
                //Console.WriteLine($"{upper} , {digit} , {space}");

                if (upper>0 && digit>0 && space==0)break;

                if(upper <= 0) Console.WriteLine("At least one uppercase letter");

                if(digit <= 0) Console.WriteLine("At least one digit");

                if(space != 0) Console.WriteLine("No spaces allowed");

                Console.WriteLine();
                tries++;

            }
            while (tries < 5);

            if(tries<5) Console.WriteLine("Password accepted!");
            else Console.WriteLine("Account locked");

        }
    }
}
