namespace mssa_2._4._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Input the 1st number :"); 
            int num1 = int.Parse(Console.ReadLine()); 

            Console.WriteLine("Input the 2nd number :");
            int num2 = int.Parse(Console.ReadLine());

            Console.WriteLine("Input the 3rd number :"); 
            int num3 = int.Parse(Console.ReadLine());
            
            int largest = num1;
            int position = 1;

            if (num2 > largest)
            {
                largest = num2;
                position = 2;
            }
            if (num3 > largest)
            {
                largest = num3;
                position = 3;
            }

            Console.WriteLine($"The {position} Number is the greatest among three");
        }
    }
}
