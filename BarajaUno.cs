using System;
using System.Collections.Generic;
using System.Linq;

namespace Uno
{
    public enum TipoCartaUno
    {
        Numero,
        Bloqueo,
        Reversa,
        Mas2,  
        Comodin,
        Mas4  
    }

    public enum ColorUno
    {
        Azul,
        Rojo,
        Verde,
        Amarillo,
        Comodines // Comodines
    }

    public class CartaUno
    {
        public TipoCartaUno Tipo { get; private set; }
        public ColorUno Color { get; private set; }
        public int? Numero { get; private set; }

        public CartaUno(TipoCartaUno tipo, ColorUno color, int? numero = null)
        {
            Tipo = tipo;
            Color = color;
            Numero = numero;
        }

        public override string ToString()
        {
            return Tipo == TipoCartaUno.Numero
                ? $"{Numero} de {Color}"
                : $"{Tipo} {(Color == ColorUno.Comodines ? "" : $"de {Color}")}";
        }
    }

    public interface IBaraja<T>
    {
        void Generar();
        void Mezclar();
        T Robar();
        int CartasDisponibles();
        void MostrarTodas();
    }

    public class BarajaUno : IBaraja<CartaUno>
    {
        private static readonly ColorUno[] Colores = new[] { ColorUno.Azul, ColorUno.Rojo, ColorUno.Verde, ColorUno.Amarillo };

        public List<CartaUno> Cartas { get; private set; }

        private Random rng;

        public BarajaUno(int? seed = null)
        {
            Cartas = new List<CartaUno>();
            rng = seed.HasValue ? new Random(seed.Value) : new Random();
            Generar();
        }

        // Genera las 108 cartas según especificación (sin jokers)
        public void Generar()
        {
            Cartas.Clear();

            // 1) Cartas numéricas:
            // Por color: 1 copia del 0, 2 copias de cada 1..9
            foreach (var color in Colores)
            {
                // Un 0 por color
                Cartas.Add(new CartaUno(TipoCartaUno.Numero, color, 0));

                // Dos copias de 1..9 por color
                for (int num = 1; num <= 9; num++)
                {
                    Cartas.Add(new CartaUno(TipoCartaUno.Numero, color, num));
                    Cartas.Add(new CartaUno(TipoCartaUno.Numero, color, num));
                }
            }

            // 2) Cartas especiales con color: por color, dos de cada tipo (Bloqueo, Reversa, Mas2)
            foreach (var color in Colores)
            {
                for (int i = 0; i < 2; i++)
                {
                    Cartas.Add(new CartaUno(TipoCartaUno.Bloqueo, color));
                    Cartas.Add(new CartaUno(TipoCartaUno.Reversa, color));
                    Cartas.Add(new CartaUno(TipoCartaUno.Mas2, color));
                }
            }

            // 3) Comodines (sin color): 4 Comodin (Cambio de color) y 4 Mas4
            for (int i = 0; i < 4; i++)
            {
                Cartas.Add(new CartaUno(TipoCartaUno.Comodin, ColorUno.Comodines));
                Cartas.Add(new CartaUno(TipoCartaUno.Mas4, ColorUno.Comodines));
            }

            // Al terminar, deberíamos tener 108 cartas
            // (opcional) validar y lanzar excepción si hay un conteo incorrecto
            if (Cartas.Count != 108)
                throw new InvalidOperationException($"La baraja UNO generada debe tener 108 cartas, pero se generaron {Cartas.Count}.");
        }

        // Mezcla la baraja (Fisher–Yates)
        public void Mezclar()
        {
            int n = Cartas.Count;
            for (int i = n - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                var temp = Cartas[i];
                Cartas[i] = Cartas[j];
                Cartas[j] = temp;
            }
        }

        // Robar la carta de arriba (índice 0 = arriba) - devuelve null si no hay cartas
        // Aquí devolvemos excepción si está vacío para forzar manejo correcto en el juego.
        public CartaUno Robar()
        {
            if (Cartas.Count == 0)
                throw new InvalidOperationException("No quedan cartas");

            var top = Cartas[0];
            Cartas.RemoveAt(0);
            return top;
        }

        public int CartasDisponibles() => Cartas.Count;

        // Método utilitario para depuración / pruebas
        public void MostrarTodas()
        {
            foreach (var c in Cartas)
                Console.WriteLine(c.ToString());
            Console.WriteLine($"Total cartas: {Cartas.Count}");
        }
    }
}
