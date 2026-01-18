internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Este programa repetirá los números impares del 1 al 100.");

        int numero = 1;

        do
        {
            Console.WriteLine(numero);
            numero += 2;
        } while (numero <= 100);

        Console.WriteLine("El programa ha terminado...");
    }
}
