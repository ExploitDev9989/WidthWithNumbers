namespace WidthWithNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Enter your desired number: ");
            int number = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter your desired width");
            int width = int.Parse(Console.ReadLine());

            for (int i = 1; i <= number; i++)
            {
                for (int j = 0; j < (width - i + 1); j++)
                {
                    Console.Write(number);
                }
                Console.WriteLine();
            }
        }
    }
}
