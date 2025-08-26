using System;

class Program
{
    static void Main()
    {
        // Solicitar los tres números al usuario
        Console.WriteLine("Ingrese el primer número:");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese el segundo número:");
        double num2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese el tercer número:");
        double num3 = Convert.ToDouble(Console.ReadLine());

        // Calcular el promedio
        double promedio = (num1 + num2 + num3) / 3;

        // Mostrar el resultado
        Console.WriteLine("El promedio de los tres números es: " + promedio);

        // Pausar para que el usuario vea el resultado
        Console.ReadKey();
    }
}
