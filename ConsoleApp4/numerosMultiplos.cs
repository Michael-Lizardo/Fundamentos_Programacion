internal class Program
{
    private static void Main(string[] args)
    {   
        Console.WriteLine("Este programa determinara si el numero de dos digitos es multiplo entre si.");

        System.Console.WriteLine("Ingresa un numero de dos digitos");

        int numeros = Convert.ToInt32(Console.ReadLine());

        if (numeros < 10 || numeros > 99)
        {
            System.Console.WriteLine("Escribe un numero de dos digitos.");
            return;
        }

        int decena = numeros / 10;
        int unidad = numeros % 10;

        if (decena == 0)
        {
            System.Console.WriteLine("No puede dividirse entre 0.");
            return;
        }

        if (unidad == 0)
        {
            System.Console.WriteLine("No puede dividirse entre 0.");
            return;
        }
        
        if (decena % unidad == 0)
        {
            System.Console.WriteLine($"La decena ({decena}) es multiplo de la unidad. ");
        }
        else if (unidad % decena == 0)
        {
            System.Console.WriteLine($"La unidad ({unidad}) es multiplo de la decena. ");
        }
        else
        {
            System.Console.WriteLine("Ninguno es multiplo del otro.");
        }







    }
}