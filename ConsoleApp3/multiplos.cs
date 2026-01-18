using System.Diagnostics.Contracts;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("El programa determinara si es multiplo de 6.");

        System.Console.WriteLine("Ingrese un numero:");

        int numero = Convert.ToInt32(Console.ReadLine());

        int multiplo = numero % 6;

        if(multiplo == 0)
        {
            System.Console.WriteLine("Este numero es multiplo de 6.");
        }
        else
        {
            System.Console.WriteLine("Este numero no es multiplo de 6.");
        }

    }
}