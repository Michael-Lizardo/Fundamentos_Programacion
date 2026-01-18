internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Ingrese un numero de 3 digitos. Este programa sumara cada digito.");

        int numeros = Convert.ToInt32(Console.ReadLine());

        if (numeros < 100 || numeros > 999)
        {
            System.Console.WriteLine("El numero debe tener 3 digitos.");
            return;
        }

        int centena = numeros / 100;

        int decena = (numeros /10) % 10;

        int unidad = numeros % 10;

        int sumaDigitos = centena + decena + unidad;

        System.Console.WriteLine($"La suma de {numeros} da como resultado: {sumaDigitos}.");
        Console.ReadKey();
    }
}