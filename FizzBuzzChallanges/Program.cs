using System;

    namespace FizzBuzzChallanges
    {
        class Program
        {
            static void Main(string[] args)
            {
                var res = new Divisible();
                
                Console.WriteLine($"Input 15, result is: {res.DivisibleBy(15)}"); 
                Console.WriteLine($"Input 27, result is: {res.DivisibleBy(27)}");
                Console.WriteLine($"Input 14, result is: {res.DivisibleBy(14)}");
                Console.WriteLine($"Input 4, result is: {res.DivisibleBy(4)}");
                Console.WriteLine($"Input 0, result is: {res.DivisibleBy(0)}");
                Console.WriteLine($"Input -2, result is: {res.DivisibleBy(-2)}");
                Console.WriteLine($"Input -45, result is: {res.DivisibleBy(-45)}");
                Console.WriteLine($"Input 8, result is: {res.DivisibleBy(8)}");
                Console.WriteLine($"Input -18, result is: {res.DivisibleBy(-18)}");
            }
           
        }
    }

    

  


