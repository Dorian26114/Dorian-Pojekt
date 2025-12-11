using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Jak masz na imie?");
        string name = Console.ReadLine();

        Console.WriteLine("Siema byku," + name + "z szkoły w Bogatyni");
        Console.WriteLine("Nacisnij dowolny klawisz,aby zakonczyć . . .");
        ConsoleKeyInfo key;

        do
        {
            key = Console.ReadKey(true);

        }
        while (key.Key != ConsoleKey.Q);

       
        
    }

}