internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Ingrese dos numeros. Este programa determinara cual es mayor de ambos:");

        System.Console.WriteLine("Ingrese el primer numero:");

        int numero1 = Convert.ToInt32(Console.ReadLine());

        System.Console.WriteLine("Ingrese el segundo numero:");

        int numero2 = Convert.ToInt32(Console.ReadLine());

        if (numero1 > numero2)
        {
            System.Console.WriteLine($"El {numero1} es mayor que el {numero2}.");
        }
        else
        {
            System.Console.WriteLine($"{numero2} es mayor que {numero1}");

        }
        Console.ReadKey();

    }
}