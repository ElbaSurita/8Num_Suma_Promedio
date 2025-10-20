using System;

class Num8_Suma_Promedio
{
    static void Main()
    {
        Console.WriteLine("Ingrese 8 números enteros:");
        int Num1 = Convert.ToInt32(Console.ReadLine());
        int Num2 = Convert.ToInt32(Console.ReadLine());
        int Num3 = Convert.ToInt32(Console.ReadLine());
        int Num4 = Convert.ToInt32(Console.ReadLine());
        int Num5 = Convert.ToInt32(Console.ReadLine());
        int Num6 = Convert.ToInt32(Console.ReadLine());
        int Num7 = Convert.ToInt32(Console.ReadLine());
        int Num8 = Convert.ToInt32(Console.ReadLine());

        int Suma = Num1 + Num2 + Num3 + Num4 + Num5 + Num6 + Num7 + Num8;
        double Promedio = Suma / 8.0;
        Console.WriteLine("La suma de los números es: " + Suma);
        Console.WriteLine("El promedio de los números es: " + Promedio);
    }
}