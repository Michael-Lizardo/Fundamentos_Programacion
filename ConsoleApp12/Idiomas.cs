internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine(@"
        Seleccione un Idioma:
        [E]Español [I]Ingles [F]Frances");

        char idioma = char.ToUpper(Console.ReadLine()[0]);

        switch (idioma)
        {
            case 'E': System.Console.WriteLine("Hola! Como estas? ");
            break;

            case 'I': System.Console.WriteLine("Hello! How are you? ");
            break;
            
            case 'F': System.Console.WriteLine("Bonjour! comment ça va? ");
            break;

        }
    }
}