internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Este programa mostrará los números ascendiendo o descendiendo dependiendo.");

        Console.Write("Ingrese el primer dígito: ");
        int num1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Ingrese el segundo dígito: ");
        int num2 = Convert.ToInt32(Console.ReadLine());

        if (num1 > num2)
        {
            int contador = num1;
            do
            {
                Console.WriteLine(contador);
                contador--;
            } while (contador >= num2);
        }
        else
        {
            int contador = num1;
            do
            {
                Console.WriteLine(contador);
                contador++;
            } while (contador <= num2);
        }

        Console.WriteLine(@"El programa terminó...
Presione Enter para cerrar el programa.");
        Console.ReadKey();
    }
}
