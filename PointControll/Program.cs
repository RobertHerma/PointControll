using System;

namespace PointControll
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Sisesta punktisumma: ");
            string? sisend = Console.ReadLine();

            if (int.TryParse(sisend, out int punktisumma))
            {
                if (punktisumma >= 50)
                {
                    Console.WriteLine("Tulemus: arvestatud.");
                }
                else
                {
                    Console.WriteLine("Tulemus: harjuta veel.");
                }
            }
            else
            {
                Console.WriteLine("Palun sisesta korrektne täisarv.");
            }
        }
    }
}