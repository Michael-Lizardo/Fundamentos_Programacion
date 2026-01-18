internal class Program
{
    private static void Main(string[] args)
    {
        System.Console.WriteLine("Ingrese un numero del 1 al 7, este programa mostrara el dia correspondiente.");

        int dia = Convert.ToInt32(Console.ReadLine());

        switch (dia)
        {
            case 1: System.Console.WriteLine("Lunes");
            break;
        
            case 2: System.Console.WriteLine("Martes");
            break;
        
            case 3: System.Console.WriteLine("Miercoles");
            break;
        
            case 4: System.Console.WriteLine("Jueves");
            break;
        
            case 5: System.Console.WriteLine("Viernes");
            break;
        
            case 6: System.Console.WriteLine("Sabado");
            break;
        
            case 7: System.Console.WriteLine("Domingo");
                break;

            default: System.Console.WriteLine("El numero tiene que ser entre 1 al 7.");
                break;    
        }








    }
}