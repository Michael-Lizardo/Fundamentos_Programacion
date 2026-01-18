internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Este programa determinara la Edad suya.");

        System.Console.WriteLine("Ingrese su edad:");

        int edad = Convert.ToInt32(Console.ReadLine());


        if (edad <= 0)
        {
            System.Console.WriteLine("La edad no puede ser 0.");
            return;
        }
        if (edad >= 50)
        {
            System.Console.WriteLine("Usted es abuelo.");
        }
        else if (edad >= 30)
        {
            System.Console.WriteLine("Usted es padre.");
        }
        else
        {
            System.Console.WriteLine("Usted es Hijo.");
        }



    }
}