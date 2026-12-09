using System;

class Program
{
    static void Main()
    {
        Console.Write("Sisesta punktisumma: ");
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int points))
        {
            if (points >= 50)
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