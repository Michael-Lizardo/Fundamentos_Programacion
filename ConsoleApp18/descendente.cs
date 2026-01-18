internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Ingrese un número y este programa lo disminuirá hasta el 0.");

        Console.Write("Introduzca el número: ");
        int numero = Convert.ToInt32(Console.ReadLine());

        if (numero < 1)
        {
            Console.WriteLine("El número no puede ser menor a 1.");
            return;
        }

        do
        {
            Console.WriteLine(numero);
            numero--;
        } while (numero >= 1);

        Console.WriteLine("¡Programa terminado!");
    }
}
