using System;

class Program
{
    static void Main()
    {
        Calculadora calculadora = new Calculadora();

        int resultado = calculadora.Sumar(2, 3);

        Console.WriteLine("Hola Jenkins con C# 🚀");
        Console.WriteLine("Resultado de la suma: " + resultado);
    }
}

public class Calculadora
{
    public int Sumar(int a, int b)
    {
        return a + b;
    }
}