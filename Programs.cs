using System;
using System.Collections.Generic;

    static void Main(string[] args)
    int opcion;
    {
        System.Console.WriteLine("Cuantos jugadores jugaran");
        var jugadores = Console.ReadLine;

        System.Console.WriteLine("Que juego quieres jugar");
        do
        {
            System.Console.WriteLine("1. Blackjack");
            System.Console.WriteLine("2. UNO");
            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Opción inválida. Intente de nuevo.");
                continue;
            }

            switch (opcion)
            {
            case 1:
                                    break;
            case 2:
                    break;
            }
        }
    }

