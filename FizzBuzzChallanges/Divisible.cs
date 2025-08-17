namespace FizzBuzzChallanges;

public class Divisible
{
    public string DivisibleBy(int number)
    {
        string result = "Not Divisible by 3 or 5";
        if (number==0 || number == null)
        {
            return "0 is Not Divisible";
        }
        else if (number % 3 == 0 && number % 5 == 0)
        {
            result = "fizzbuzz";
        }
        else if (number % 3 == 0)
        {
            result = "fizz";
        }
        else if (number % 5 == 0)
        {
            result = "buzz";
        }

        return result;
    }
}