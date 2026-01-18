internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Este programa organizara en orden ascendente el numero que pongas.");

        System.Console.WriteLine("Ingrese un numero el primer digito:");

        int num1 = Convert.ToInt32(Console.ReadLine());

        System.Console.WriteLine("Ingrese un numero el segundo digito:");

        int num2 = Convert.ToInt32(Console.ReadLine());

        System.Console.WriteLine("Ingrese un numero el tercer digito:");

        int num3 = Convert.ToInt32(Console.ReadLine());

        if (num1 < num2 && num2 < num3)
        {
            System.Console.WriteLine($"{num1}{num2}{num3}");
        }
        else if (num2 < num1 && num1 < num3)
        {
            System.Console.WriteLine($"{num2}{num1}{num3}");
        }
        else if (num3 < num2 && num2 < num1)
        {
            System.Console.WriteLine($"{num3}{num2}{num1}");
        }
        else if (num1 < num3 && num3 < num2)
        {
            System.Console.WriteLine($"{num1}{num3}{num2}");
        }
        else if (num2 < num3 && num3 < num1)
        {
            System.Console.WriteLine($"{num2}{num3}{num1}");
        }   
        else if (num3 < num1 && num1 < num2)
        {
            System.Console.WriteLine($"{num3}{num1}{num2}");
        }
        else
        {
            System.Console.WriteLine("Los numeros estan repetidos.");
        }






    }
}