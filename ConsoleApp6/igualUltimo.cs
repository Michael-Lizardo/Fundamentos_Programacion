internal class Program
{
    private static void Main(string[] args)
    {
         Console.WriteLine("Ingrese un numero de 3 digitos. Este programa revisara si el primer digito es igual al ultimo.");

        int numeros = Convert.ToInt32(Console.ReadLine());

        if (numeros < 100 || numeros > 999)
        {
            System.Console.WriteLine("El numero debe tener 3 digitos.");
            return;
        }

        int centena = numeros / 100;

        int decena = (numeros /10) % 10;

        int unidad = numeros % 10;

        if (centena == unidad)
        {
            System.Console.WriteLine("El primer numero es igual al ultimo.");
        }
        else
        {
            System.Console.WriteLine("El primer digito es diferente al ultimo.");
        }
    }
}