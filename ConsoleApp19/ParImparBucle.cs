internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Este programa multiplicará y mostrará si el resultado es par o impar.");

        Console.Write("Introduzca un número: ");
        int numero = Convert.ToInt32(Console.ReadLine());

        int multiplicacion = numero * 5;

        if (multiplicacion % 2 == 0)
        {
            Console.WriteLine("El resultado es par.");
            int contador = numero;
            do
            {
                Console.WriteLine(contador);
                contador++;
            } while (contador <= multiplicacion);
        }
        else
        {
            Console.WriteLine("El resultado es impar.");
            int contador = multiplicacion;
            do
            {
                Console.WriteLine(contador);
                contador--;
            } while (contador >= numero);
        }

        Console.WriteLine("El programa ha acabado...");
        Console.ReadLine();
    }
}
