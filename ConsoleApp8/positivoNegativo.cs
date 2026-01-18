using System.Net.Sockets;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Este Programa determinara si los numeros son positivos o negativos.");

        int numeros = Convert.ToInt32(Console.ReadLine());

        if(numeros == 0)
        {
            System.Console.WriteLine("El numero es neutro (0).");
        }

        if (numeros > 0)
        {
            System.Console.WriteLine("Este numero es positivo.");
        }
        if(numeros < 0)
        {
            System.Console.WriteLine("Este numero es negativo.");
        }

    }
}