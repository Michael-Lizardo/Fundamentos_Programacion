 
    internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Este programa repetirá los números del 1 al 500.");

        int numero = 1;

        do
        {
            Console.WriteLine(numero);
            numero++;
        } while (numero <= 500);
    }
}
