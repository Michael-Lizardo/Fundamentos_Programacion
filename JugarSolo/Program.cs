using System;
using System.IO;
using System.Threading;

class Program
{
    static void Main()
    {
        BarraDeCarga();
        MostrarAnimacionBienvenida();

        while (true)
        {
            int opcion = MostrarMenuPrincipal();

            switch (opcion)
            {
                case 1:
                    JugadorSolo();
                    break;

                case 2:
                    JugarEnPareja();
                    break;

                case 3:
                    AdministradorCategorias();
                    break;

                case 4:
                    MostrarHistorial();
                    Console.ReadKey();
                    break;

                case 5:
                    SalirDelPrograma();
                    continue;

                default:
                    Console.Clear();
                    EscribirCentradoRojo("Opción no válida. Presiona cualquier tecla...");
                    Console.ReadKey();
                    Console.ResetColor();
                    break;
            }
        }
    }

    static int MostrarMenuPrincipal()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Blue;

        string[] asciiTitulo = new string[]
        {
        " __  __ _____ _   _ _   _   ____   ____  ___ _   _  ____ ___ ____   _    _     ",
        " |  \\/  | ____| \\ | | | | |  |  _ \\|  _ \\|_ _| \\ | |/ ___|_ _|  _ \\ / \\  | |    ",
        " | |\\/| |  _| |  \\| | | | |  | |_) | |_) || ||  \\| | |    | || |_) / _ \\ | |    ",
        " | |  | | |___| |\\  | |_| |  |  __/|  _ < | || |\\  | |___ | ||  __/ ___ \\| |___ ",
        " |_|  |_|_____|_| \\_|\\___/   |_|   |_| \\_\\___|_| \\_|\\____|___|_| /_/   \\_\\_____|",
        "                                                                                ",
        "-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*"
        };

        int consoleWidth = Console.WindowWidth;
        int top = 2;


        foreach (var linea in asciiTitulo)
        {
            int left = (consoleWidth - linea.Length) / 2;
            Console.SetCursorPosition(left, top++);
            Console.WriteLine(linea);
        }


        Console.ForegroundColor = ConsoleColor.Cyan;


        string[] opciones = new string[]
        {
        "Jugar solo",
        "Jugar en pareja",
        "Administración de categorías",
        "Historial de ganadores",
        "Salir"

        };


        int numWidth = 3;
        int menuWidth = 0;

        foreach (var opcion in opciones)
            if (opcion.Length > menuWidth) menuWidth = opcion.Length;

        int leftMenu = (consoleWidth - (numWidth + menuWidth)) / 2;
        top += 1;


        for (int i = 0; i < opciones.Length; i++)
        {
            Console.SetCursorPosition(leftMenu, top++);
            Console.Write($"{i + 1}. {opciones[i]}");
        }


        string lineaDecorativa = "-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*";
        int leftLinea = (consoleWidth - lineaDecorativa.Length) / 2;
        top++;
        Console.SetCursorPosition(leftLinea, top++);
        Console.WriteLine(lineaDecorativa);


        string prompt = "=> ";
        Console.SetCursorPosition(leftMenu, top + 1);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write(prompt);
        Console.ForegroundColor = ConsoleColor.Green;

        string? input = Console.ReadLine();
        Console.ResetColor();

        if (int.TryParse(input, out int opcionSeleccionada))
            return opcionSeleccionada;

        return -1;
    }



    static void JugadorSolo()
    {
        Console.Clear();
        EscribirCentradoCyan("MODO SOLO \n");


        string? inputJugador = LeerEntradaVerde("Escribe tu nombre: ");
        if (string.IsNullOrWhiteSpace(inputJugador))
        {
            EscribirCentradoRojo("Nombre inválido.");
            Console.ReadKey();
            return;
        }
        string jugador = inputJugador.Trim();

        int rondas = 0;
        do
        {

            string? inputRondas = LeerEntradaVerde("¿Cuántas rondas deseas jugar?: ");
            if (!int.TryParse(inputRondas, out rondas) || rondas < 1)
            {
                EscribirCentradoRojo("Debes ingresar un número válido.");
                rondas = 0;
            }
        } while (rondas < 1);

        for (int r = 1; r <= rondas; r++)
        {
            Console.Clear();
            EscribirCentradoCyan($"RONDA {r} de {rondas}\n");
            EscribirCentradoCyan($"Bien {jugador}, eligiendo categoría...\n");

            string? archivo = ElegirCategoria();
            if (archivo == null) return;

            string[] palabras = LeerPalabras(archivo);

            if (palabras.Length == 0)
            {
                EscribirCentradoRojo("La categoría está vacía.");
                Console.ReadKey();
                return;
            }

            if (rondas > palabras.Length)
            {
                Console.Clear();


                ConsoleColor colorOriginal = Console.ForegroundColor;


                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine($"\nLa categoría solo tiene {palabras.Length} palabra(s).");
                Console.WriteLine($"No puedes jugar {rondas} rondas.");
                Console.WriteLine("Reduce las rondas o agrega más palabras.");


                Console.ForegroundColor = colorOriginal;

                Console.ReadKey();
                return;

            }

            string palabra = ObtenerPalabraAleatoria(palabras);

            EscribirCentradoCyan($"\nPerfecto {jugador}, preparando tu palabra...");
            Thread.Sleep(1000);


            JugarRondaSolo(palabra, jugador);


        }

        Console.Clear();
        EscribirCentradoCyan($"¡Juego finalizado, {jugador}! Gracias por jugar");
        Console.ReadKey();
    }



    static void JugarRondaSolo(string palabra, string jugador)
    {
        palabra = palabra.ToLower();
        char[] progreso = new string('_', palabra.Length).ToCharArray();

        int intentos = 7;

        while (intentos > 0 && new string(progreso) != palabra)
        {
            Console.Clear();
            EscribirCentradoCyan($"Es hora de jugar {jugador}\n");
            EscribirCentradoCyan("Adivina la palabra:");
            EscribirCentradoCyan(new string(progreso));
            EscribirCentradoCyan("Intentos restantes: " + intentos);

            char letra;

            while (true)
            {
                string input = LeerEntradaVerde("Ingresa una letra: ");
                if (!string.IsNullOrEmpty(input) && input.Length == 1 && char.IsLetter(input[0]))
                {
                    letra = char.ToLower(input[0]);
                    break;
                }
                else
                {
                    EscribirCentradoRojo("Debes ingresar SOLO una letra.");
                }
            }

            bool acierto = false;

            for (int i = 0; i < palabra.Length; i++)
            {
                if (palabra[i] == letra)
                {
                    progreso[i] = letra;
                    acierto = true;
                }
            }

            if (acierto)
            {
                EscribirCentradoCyan("¡Correcto!");
            }
            else
            {
                EscribirCentradoRojo("Fallaste.");
                intentos--;
            }

            Thread.Sleep(700);
        }

        Console.Clear();
        if (new string(progreso) == palabra)
        {
            EscribirCentradoCyan($"¡Felicidades {jugador}! Ganaste.");
            EscribirCentradoCyan("La palabra era: " + palabra);
        }
        else
        {
            EscribirCentradoRojo($"Lo siento {jugador}, perdiste.");
            EscribirCentradoCyan("La palabra correcta era: " + palabra);
        }

        EscribirCentradoCyan("Presiona cualquier tecla para continuar...");
        Console.ReadKey();
    }

    static void JugarEnPareja()
    {
        Console.Clear();
        EscribirCentradoCyan("MODO EN PAREJA\n");


        string? inputJ1 = LeerEntradaVerde("Nombre del Jugador 1: ");
        if (string.IsNullOrWhiteSpace(inputJ1))
        {
            EscribirCentradoRojo("Nombre inválido.");
            Console.ReadKey();
            return;
        }
        string j1 = inputJ1.Trim();

        string? inputJ2 = LeerEntradaVerde("Nombre del Jugador 2: ");
        if (string.IsNullOrWhiteSpace(inputJ2))
        {
            EscribirCentradoRojo("Nombre inválido.");
            Console.ReadKey();
            return;
        }
        string j2 = inputJ2.Trim();

        string? archivo = ElegirCategoria();
        if (archivo == null) return;

        string[] palabras = LeerPalabras(archivo);

        if (palabras.Length < 2)
        {
            EscribirCentradoRojo("Esa categoría no tiene suficientes palabras.");
            Console.ReadKey();
            return;
        }

        int rondas = 0;
        do
        {
            string? inputRondas = LeerEntradaVerde("\n¿Cuántas rondas desean jugar? (1 = 1 turno cada uno): ");
            if (!int.TryParse(inputRondas, out rondas) || rondas < 1)
            {
                EscribirCentradoRojo("Debe ser un número válido.");
                rondas = 0;
                continue;
            }

            int necesarias = rondas * 2;
            if (palabras.Length < necesarias)
            {
                EscribirCentradoRojo($"Necesitan mínimo {necesarias} palabras.");
                rondas = 0;
            }

        } while (rondas < 1);

        EscribirCentradoCyan("\nIniciando partida...");
        Thread.Sleep(800);

        int aciertosJ1 = 0, aciertosJ2 = 0;
        Random rand = new Random();
        string[] bolsa = (string[])palabras.Clone();

        for (int r = 1; r <= rondas; r++)
        {
            Console.Clear();
            EscribirCentradoCyan($"RONDA {r}/{rondas} \n");

            string palabra1 = ExtraerPalabra(bolsa, rand);
            EscribirCentradoCyan($"Turno de {j1}");
            bool ganoJ1 = JugarRondaRetornandoExito(palabra1, j1);
            if (ganoJ1) aciertosJ1++;

            string palabra2 = ExtraerPalabra(bolsa, rand);
            EscribirCentradoCyan($"\nTurno de {j2}");
            bool ganoJ2 = JugarRondaRetornandoExito(palabra2, j2);
            if (ganoJ2) aciertosJ2++;
        }

        string ganador;
        if (aciertosJ1 > aciertosJ2)
            ganador = j1;
        else if (aciertosJ2 > aciertosJ1)
            ganador = j2;
        else
            ganador = "Empate";

        Console.Clear();
        EscribirCentradoCyan(" RESULTADOS\n");
        EscribirCentradoCyan($"{j1}: {aciertosJ1} aciertos");
        EscribirCentradoCyan($"{j2}: {aciertosJ2} aciertos\n");
        EscribirCentradoCyan("Ganador: " + ganador);
        EscribirCentradoCyan("\nPresiona cualquier tecla para continuar...");
        Console.ReadKey();

        GuardarHistorialPareja(j1, j2, ganador);
    }



    static bool JugarRondaRetornandoExito(string palabra, string jugador)
    {
        palabra = palabra.ToLower();
        char[] progreso = new string('_', palabra.Length).ToCharArray();
        int intentos = 7;

        while (intentos > 0 && new string(progreso) != palabra)
        {
            Console.Clear();
            EscribirCentradoCyan($"Turno de {jugador}\n");
            EscribirCentradoCyan("Adivina la palabra:");
            EscribirCentradoCyan(new string(progreso));
            EscribirCentradoCyan("Intentos restantes: " + intentos);

            char letra;

            while (true)
            {
                string input = LeerEntradaVerde("Ingresa una letra: ");
                if (!string.IsNullOrEmpty(input) && input.Length == 1 && char.IsLetter(input[0]))
                {
                    letra = char.ToLower(input[0]);
                    break;
                }
                else
                {
                    EscribirCentradoRojo("Debes ingresar SOLO una letra.");
                }
            }

            bool acierto = false;

            for (int i = 0; i < palabra.Length; i++)
            {
                if (palabra[i] == letra)
                {
                    progreso[i] = letra;
                    acierto = true;
                }
            }

            if (acierto)
                EscribirCentradoCyan("¡Correcto!");
            else
            {
                EscribirCentradoRojo("Fallaste!");
                intentos--;
            }

            Thread.Sleep(700);
        }

        if (new string(progreso) == palabra)
        {
            EscribirCentradoCyan($"\n¡Correcto {jugador}! La palabra era: {palabra}");
            Thread.Sleep(600);
            return true;
        }
        else
        {
            EscribirCentradoRojo($"\nFallaste {jugador}. La palabra era: {palabra}");
            Thread.Sleep(600);
            return false;
        }
    }



    static string ExtraerPalabra(string[] palabras, Random rnd)
    {
        int index = rnd.Next(palabras.Length);
        string palabra = palabras[index];

        palabras[index] = palabras[palabras.Length - 1];
        Array.Resize(ref palabras, palabras.Length - 1);

        return palabra;
    }

    static string? ElegirCategoria()
    {
        Directory.CreateDirectory("Categorias");
        string[] categorias = Directory.GetFiles("Categorias", "*.txt");

        if (categorias.Length == 0)
        {
            EscribirCentradoRojo("No hay categorías creadas.");
            EscribirCentradoCyan("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();
            return null;
        }

        int opcion = -1;

        do
        {
            Console.Clear();
            EscribirCentradoCyan("Categorías disponibles, elija una:\n");

            for (int i = 0; i < categorias.Length; i++)
            {
                EscribirCentradoCyan($"{i + 1}. {Path.GetFileNameWithoutExtension(categorias[i])}");
            }

            string? input = LeerEntradaVerde("\n ");
            if (!int.TryParse(input, out opcion) || opcion < 1 || opcion > categorias.Length)
            {
                EscribirCentradoRojo("Opción inválida.");
                EscribirCentradoCyan("Presiona cualquier tecla para intentar de nuevo...");
                Console.ReadKey();
                opcion = -1;
            }

        } while (opcion == -1);

        return categorias[opcion - 1];
    }


    static string[] LeerPalabras(string ruta)
    {
        return File.ReadAllLines(ruta);
    }

    static string ObtenerPalabraAleatoria(string[] palabras)
    {
        Random random = new Random();
        return palabras[random.Next(palabras.Length)];
    }


    static void GuardarHistorialPareja(string j1, string j2, string ganador)
    {
        string archivo = "historial.txt";
        string fecha = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

        string linea = $"[{fecha}] {j1} vs {j2} | Ganador: {ganador}";
        File.AppendAllText(archivo, linea + "\n");
    }

    static void MostrarHistorial()
    {
        Console.Clear();
        string archivo = "historial.txt";

        if (File.Exists(archivo))
        {
            string contenido = File.ReadAllText(archivo).Trim();

            if (string.IsNullOrEmpty(contenido))
            {
                EscribirCentradoRojo("No hay historial registrado.");
            }
            else
            {
                EscribirCentradoCyan("HISTORIAL\n");
                foreach (string linea in contenido.Split('\n'))
                {
                    if (!string.IsNullOrWhiteSpace(linea))
                        EscribirCentradoCyan(linea.Trim());
                }
            }
        }
        else
        {
            EscribirCentradoRojo("No existe historial.");
        }

        EscribirCentradoCyan("\nPresiona cualquier tecla para continuar...");
        Console.ReadKey();
    }


    static void SalirDelPrograma()
    {
        while (true)
        {
            string? input = LeerEntradaVerde("\n¿Seguro que deseas salir? (S/N): ");

            if (string.IsNullOrWhiteSpace(input))
            {
                EscribirCentradoRojo("Debes escribir S o N.");
                continue;
            }

            string respuesta = input.Trim().ToUpper();

            if (respuesta == "S")
            {
                EscribirCentradoCyan("\nGracias por jugar!");
                Thread.Sleep(600); // Pequeña pausa antes de salir
                BarraDeCarga();
                Environment.Exit(0);
            }
            else if (respuesta == "N")
            {
                EscribirCentradoCyan("\nRegresando al menú...");
                Thread.Sleep(600);
                return;
            }
            else
            {
                EscribirCentradoRojo("Opción no válida. Debes escribir S o N.");
            }
        }
    }



    static void AdministradorCategorias()
    {
        Directory.CreateDirectory("Categorias");
        int opcion;

        string[] opciones = new string[]
        {
        "Listar categorías",
        "Crear nueva categoría",
        "Agregar palabra a categoría",
        "Volver al menú principal"
        };

        string[] asciiTitulo = new string[]
    {


@"   _       _           _       _     _                 _            ",
@"    /_\   __| |_ __ ___ (_)_ __ (_)___| |_ _ __ __ _  __| |  ___   _ __  ",
@"   //_\\ / _` | '_ ` _ \| | '_ \| / __| __| '__/ _` |/ _` | /    \  '__| ",
@"   /  _  \ (_| | | | | | | | | | | \__ \ |_| | | (_| | (_| ||  __  || |    ",
@"   \_/ \_/\__,_|_| |_| |_|_| |_|_|_|___/\__|_|  \__,_|\__,_| \ ___/ |_|    ",
@"",
@"                     ------DE CATEGORIAS------                            "

    };



        do
        {
            Console.Clear();
            int consoleWidth = Console.WindowWidth;
            int top = 2;


            Console.ForegroundColor = ConsoleColor.Blue;
            foreach (var linea in asciiTitulo)
            {
                int left = (consoleWidth - linea.Length) / 2;
                if (left < 0) left = 0;
                Console.SetCursorPosition(left, top++);
                Console.WriteLine(linea);
            }


            Console.ForegroundColor = ConsoleColor.Cyan;
            top++;


            int numWidth = 3;
            int menuWidth = 0;
            foreach (var opcionTexto in opciones)
                if (opcionTexto.Length > menuWidth) menuWidth = opcionTexto.Length;

            int leftMenu = (consoleWidth - (numWidth + menuWidth)) / 2;


            for (int i = 0; i < opciones.Length; i++)
            {
                Console.SetCursorPosition(leftMenu, top++);
                Console.Write($"{i + 1}. {opciones[i]}");
            }


            string lineaDecorativa = "-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*";
            int leftLinea = (consoleWidth - lineaDecorativa.Length) / 2;
            top++;
            Console.SetCursorPosition(leftLinea, top++);
            Console.WriteLine(lineaDecorativa);


            string prompt = "=> ";
            Console.SetCursorPosition(leftMenu, top + 1);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(prompt);
            Console.ForegroundColor = ConsoleColor.Cyan;

            string? input = Console.ReadLine();
            if (!int.TryParse(input, out opcion))
                opcion = 0;

            switch (opcion)
            {
                case 1:
                    ListaCategorias();
                    Console.ReadKey();
                    break;

                case 2:
                    CrearNuevaCategoria();
                    break;

                case 3:
                    AgregarPalabraACategoria();
                    break;
            }

        } while (opcion != 4);
    }


    static void ListaCategorias()
    {
        Console.Clear();
        EscribirCentradoCyan("\nCategorías disponibles:\n");

        string[] archivos = Directory.GetFiles("Categorias", "*.txt");

        if (archivos.Length == 0)
        {
            EscribirCentradoRojo("(No hay categorías creadas)");
        }
        else
        {
            for (int i = 0; i < archivos.Length; i++)
            {
                EscribirCentradoCyan($"{i + 1}. {Path.GetFileNameWithoutExtension(archivos[i])}");
            }
        }

        EscribirCentradoCyan("\nPresiona cualquier tecla para continuar...");
        Console.ReadKey();
    }


    static void CrearNuevaCategoria()
    {
        Console.Clear();


        string? entrada = "";
        while (string.IsNullOrWhiteSpace(entrada))
        {
            entrada = LeerEntradaVerde("Nombre de la nueva categoría: ");

            if (string.IsNullOrWhiteSpace(entrada))
                EscribirCentradoRojo("El nombre no puede estar vacío.");
                return;
        }

        string nombre = entrada.Trim();
        string ruta = Path.Combine("Categorias", nombre + ".txt");

        if (File.Exists(ruta))
        {
            EscribirCentradoRojo("La categoría ya existe.");
            EscribirCentradoCyan("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();
            return;
        }


        using (StreamWriter sw = File.CreateText(ruta))
        {
            EscribirCentradoCyan("\nCategoría creada correctamente.");


            string respuesta = LeerEntradaVerde("¿Agregar palabras ahora? (s/n): ").Trim().ToLower();

            if (respuesta == "s")
            {
                EscribirCentradoCyan("\nEscribe palabras ('salir' para terminar):");

                while (true)
                {
                    string? palabraInput = LeerEntradaVerde("> ");
                    if (palabraInput == null) continue;

                    string palabra = palabraInput.Trim().ToLower();

                    if (palabra == "salir") break;

                    if (palabra != "")
                        sw.WriteLine(palabra);
                }
            }
        }

        EscribirCentradoCyan("\nProceso finalizado.");
        EscribirCentradoCyan("Presiona cualquier tecla para continuar...");
        Console.ReadKey();
    }



    static void AgregarPalabraACategoria()
    {
        Console.Clear();
        ListaCategorias();


        string? entradaCategoria = LeerEntradaVerde("\nEscribe el nombre EXACTO de la categoría: ");

        if (string.IsNullOrWhiteSpace(entradaCategoria))
        {
            EscribirCentradoRojo("Entrada inválida.");
            EscribirCentradoCyan("Presiona cualquier tecla para continuar...");
            Console.ReadKey();
            return;
        }

        string nombre = entradaCategoria.Trim();
        string ruta = Path.Combine("Categorias", nombre + ".txt");

        if (!File.Exists(ruta))
        {
            EscribirCentradoRojo("Esa categoría no existe.");
            EscribirCentradoCyan("Presiona cualquier tecla para continuar...");
            Console.ReadKey();
            return;
        }

        EscribirCentradoCyan("\nEscribe palabras ('salir' para terminar):");

        using (StreamWriter sw = File.AppendText(ruta))
        {
            string palabra = "";

            while (palabra != "salir")
            {
                string? entradaPalabra = LeerEntradaVerde("> ");
                if (entradaPalabra == null) continue;

                palabra = entradaPalabra.Trim().ToLower();

                if (palabra != "salir" && palabra != "")
                    sw.WriteLine(palabra);
            }
        }

        EscribirCentradoCyan("\nPalabras agregadas correctamente.");
        EscribirCentradoCyan("Presiona cualquier tecla para continuar...");
        Console.ReadKey();
    }

    static void MostrarAnimacionBienvenida()
    {
        Console.Clear();
        Console.CursorVisible = false;

        string titulo = "(------------------------------------Bienvenidos a------------------------------------)";
        string[] arteAscii = new string[]
        {
        @"      ______   __           ________   ___   ___   ______   ______    ______   ________   ______   ______       ",
        @"     /_____/\ /_/\         /_______/\ /__/\ /__/\ /_____/\ /_____/\  /_____/\ /_______/\ /_____/\ /_____/\      ",
        @"      \::::_\/_\:\ \        \::: _  \ \\::\ \\  \ \\:::_ \ \\:::_ \ \ \:::__\/ \::: _  \ \\:::_ \ \\:::_ \ \     ",
        @"       \:\/___/\\:\ \        \::(_)  \ \\::\/_\ .\ \\:\ \ \ \\:(_) ) )_\:\ \  __\::(_)  \ \\:\ \ \ \\:\ \ \ \    ",
        @"        \::___\/_\:\ \____    \:: __  \ \\:: ___::\ \\:\ \ \ \\: __ `\ \\:\ \/_/\\:: __  \ \\:\ \ \ \\:\ \ \ \   ",
        @"          \:\____/\\:\/___/\    \:.\ \  \ \\: \ \\::\ \\:\_\ \ \\ \ `\ \ \\:\_\ \ \\:.\ \  \ \\:\/.:| |\:\_\ \ \   ",
        @"           \_____\/ \_____\/     \__\/\__\/ \__\/ \::\/ \_____\/ \_\/ \_\/ \_____\/ \__\/\__\/ \____/_/ \_____\/   ",
        };

        int consoleWidth = Console.WindowWidth;
        int startY = 5;
        int tituloX = (consoleWidth - titulo.Length) / 2;


        int start = titulo.IndexOf("Bienvenidos a");
        int end = start + "Bienvenidos a".Length;

        Console.SetCursorPosition(tituloX, startY);


        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(titulo.Substring(0, start));

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write(titulo.Substring(start, end - start));


        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(titulo.Substring(end));

        int arteStartY = startY + 2;
        bool visible = true;


        for (int t = 0; t < 6; t++)
        {
            for (int i = 0; i < arteAscii.Length; i++)
            {
                int lineX = (consoleWidth - arteAscii[i].Length) / 2;
                Console.SetCursorPosition(lineX, arteStartY + i);

                if (visible)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine(arteAscii[i]);
                }
                else
                {
                    Console.WriteLine(new string(' ', arteAscii[i].Length));
                }
            }

            visible = !visible;
            Thread.Sleep(500);
        }


        for (int i = 0; i < arteAscii.Length; i++)
        {
            int lineX = (consoleWidth - arteAscii[i].Length) / 2;
            Console.SetCursorPosition(lineX, arteStartY + i);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(arteAscii[i]);
        }


        Console.SetCursorPosition((consoleWidth - 30) / 2, arteStartY + arteAscii.Length + 2);
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("Presiona cualquier tecla para continuar...");
        Console.ReadKey(true);

        Console.CursorVisible = true;
        Console.ResetColor();
    }

    static void EscribirCentradoRojo(string texto)
    {
        ConsoleColor colorOriginal = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;

        int ancho = Console.WindowWidth;
        int izquierda = (ancho - texto.Length) / 2;
        if (izquierda < 0) izquierda = 0;

        Console.SetCursorPosition(izquierda, Console.CursorTop);
        Console.WriteLine(texto);

        Console.ForegroundColor = colorOriginal;
    }

    static void EscribirCentradoCyan(string texto)
    {
        ConsoleColor colorOriginal = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Cyan;

        int ancho = Console.WindowWidth;
        int izquierda = (ancho - texto.Length) / 2;
        if (izquierda < 0) izquierda = 0;

        Console.SetCursorPosition(izquierda, Console.CursorTop);
        Console.WriteLine(texto);

        Console.ForegroundColor = colorOriginal;
    }


    static string LeerEntradaVerde(string mensaje)
    {

        EscribirCentradoCyan(mensaje);

        ConsoleColor original = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Green;

        int ancho = Console.WindowWidth;
        string flecha = "=> ";
        int izquierda = (ancho - (flecha.Length + 30)) / 2; 
        if (izquierda < 0) izquierda = 0;

        Console.SetCursorPosition(izquierda, Console.CursorTop);
        Console.Write(flecha);

        string entrada = Console.ReadLine()!;

        Console.ForegroundColor = original;
        return entrada;
    }

    static void BarraDeCarga()
    {
        for (int i = 0; i <= 100; i += 5)
        {
            Console.Write($"\rCargando... {i}%");
            Thread.Sleep(300);
        }
        Console.WriteLine("");
        Thread.Sleep(500);
    }
   
}






