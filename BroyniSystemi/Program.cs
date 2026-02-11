namespace broini_sistemi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Въведи десетично числоо:");
            int n = int.Parse(Console.ReadLine());
            string binary = "";
            while (n > 0)
            {
                binary = (n % 2) + binary;
                n /= 2;


            }
            Console.WriteLine($"Двоично: {binary}");
        }
    }
}
