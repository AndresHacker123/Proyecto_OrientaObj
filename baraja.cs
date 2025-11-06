using System;
using System.Collections.Generic;

class Carta
{
    public string Nombre { get; set; }     
    public string Figura { get; set; }      
    public List<int> Valores { get; set; }  
    public string Color { get; set; }

    public Carta(string nombre, string figura, List<int> valores, string color)
    {
        Nombre = nombre;
        Figura = figura;
        Valores = valores;
        Color = color;
    }
}

class Baraja
{
    public List<Carta> Cartas { get; private set; }

    public Baraja()
    {
        Cartas = new List<Carta>();
        GenerarCartas();
    }

    private void GenerarCartas()
    {
        string[] figuras = { "Corazones", "Diamantes", "Treboles", "Picas" };
        string[] nombres = { "AS", "Dos", "Tres", "Cuatro", "Cinco", "Seis", "Siete", "Ocho", "Nueve", "Diez", "Jack", "Queen", "King" };
        string color = { "Rojo", "Negro" };

        foreach (string figura in figuras)
        {
            foreach (string nombre in nombres)
            {
                List<int> valores;

                if (nombre == "AS")
                    valores = new List<int> { 1, 11 };
                else if (nombre == "Jack" || nombre == "Queen" || nombre == "King" || nombre == "Diez")
                    valores = new List<int> { 10 };
                else
                {
                    int valor = 0;

                    switch (nombre)
                    {
                        case "Dos":
                            valor = 2;
                            break;
                        case "Tres":
                            valor = 3;
                            break;
                        case "Cuatro":
                            valor = 4;
                            break;
                        case "Cinco":
                            valor = 5;
                            break;
                        case "Seis":
                            valor = 6;
                            break;
                        case "Siete":
                            valor = 7;
                            break;
                        case "Ocho":
                            valor = 8;
                            break;
                        case "Nueve":
                            valor = 9;
                            break;
                        default:
                            valor = 10;
                            break;
                    }
                    valores = new List<int> {valores};
                }
                Cartas.Add(new Carta(nombre, figura, valores, color));
            }
        }
    }

    public void MostrarCartas()
    {
        foreach (var carta in Cartas)
        {
            Console.WriteLine($"{carta.Nombre} de {carta.Figura} → Valor: {string.Join(" o ", carta.Valores)}");
        }
    }
}

