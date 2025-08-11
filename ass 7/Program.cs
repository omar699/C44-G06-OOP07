namespace ass_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(Maths.Add(5, 3));
            Console.WriteLine(Maths.Subtract(10, 4));
            Console.WriteLine(Maths.Multiply(6, 7));
            Console.WriteLine(Maths.Divide(20, 4));
            Console.WriteLine(Maths.Power(2, 5));
            Console.WriteLine(Maths.Average(new int[] { 10, 20, 30, 40 }));
            Console.WriteLine(Maths.ShowOperationCount());
        }
    }
}
