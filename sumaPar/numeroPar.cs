internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("El programa los sumará y determinará si la suma es par o impar.");

        System.Console.WriteLine("Ingrese el primer numero:");

        int numero1 = Convert.ToInt32(Console.ReadLine());

        System.Console.WriteLine("Ingrese el segundo numero:");

        int numero2 = Convert.ToInt32(Console.ReadLine());

        int sumaNumeros = numero1 + numero2;

        if (sumaNumeros % 2 == 0)
        {
            System.Console.WriteLine("La suma de estos numeros es par.");
        }
        else
        {
            System.Console.WriteLine("La suma de estos numeros es impar.");
        }
        Console.ReadKey();
    }
}