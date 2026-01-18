internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Este programa repetirá los números del 500 al 1.");

        int numero = 500;

        do
        {
            Console.WriteLine(numero);
            numero--;
        } while (numero >= 1);
    }
}
