internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Este programa determinara si un numero de dos digitos es par o impar.");

        System.Console.WriteLine("Ingrese el numero:");

        int numero = Convert.ToInt32(Console.ReadLine());


        int decena = numero / 10, unidad = numero % 10;
        
         
        if (decena == 0 || unidad == 0 )
        {
            System.Console.WriteLine("El numero no puede tener 0.");
            return;
        }

        if (decena % 2 == 0 && unidad % 2 == 0)
        {
            System.Console.WriteLine("El 1er digito y el 2do son pares.");
        }
        else if (decena % 2 == 1 && unidad % 2 == 0)
        {
            System.Console.WriteLine("El 1er digito es impar y el 2do digito es par.");
        }
        else if (decena % 2 == 0 && unidad % 2 == 1)
        {
            System.Console.WriteLine("El 1er digito es par y el 2do digito es impar.");
        }
        else
        {
            System.Console.WriteLine("El 1er digito y el 2do son impares");
        }
    }
}