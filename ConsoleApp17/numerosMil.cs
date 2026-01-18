internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Este programa repetirá los números del 0 al 1000 de 5 en 5.");

        int numero = 0;

        do
        {
            Console.WriteLine(numero);
            numero += 5;
        } while (numero <= 1000);
    }
}
