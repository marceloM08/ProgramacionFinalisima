string jugador = "";
int operacionActual = 0;
int dificultadActual = 0;
bool partidaGuardada = false;
bool sumaDesbloqueada = true;
bool restaDesbloqueada = false;
bool multiDesbloqueada = false;
bool divDesbloqueada = false;

//Parte Marcelo Ortega
void MenuInicial()
{
    MostrarBanner();
    System.Console.ForegroundColor = System.ConsoleColor.Cyan;
    System.Console.Write("  Ingresa tu nombre de jugador: ");
    System.Console.ResetColor();
    jugador = System.Console.ReadLine() ?? "Jugador";
    jugador = NombreArchivoSeguro(jugador);
    PrepararCarpetaDatos();


    if (!intentos.ContainsKey("SumaF"))
        InicializarEstadisticas();


    if (ExistePartidaGuardada())
    {
        CargarProgreso();
        System.Console.ForegroundColor = System.ConsoleColor.Green;
        System.Console.WriteLine("  Partida encontrada y cargada desde:");
        System.Console.WriteLine("  " + RutaCsvJugador());
        System.Console.ResetColor();
        Pausa("  Presiona una tecla para continuar...");
    }


    int opcion = 0;
    do
    {
        try
        {
            DibujarMarco("MENÚ PRINCIPAL — " + jugador, System.ConsoleColor.Yellow);
            System.Console.WriteLine("  1. Nueva partida");
            System.Console.WriteLine("  2. Continuar partida");
            System.Console.WriteLine("  3. Estadísticas");
            System.Console.WriteLine("  4. Tutorial interactivo");
            System.Console.WriteLine("  5. Salir");
            System.Console.WriteLine();
            System.Console.Write("  Selecciona una opción: ");
            opcion = LeerEntero("");


            switch (opcion)
            {
                case 1: NuevaPartida(); break;
                case 2: ContinuarPartida(); break;
                case 3: MostrarEstadisticas(); break;
                case 4: MenuTutorial(); break;
                case 5:
                    GuardarProgreso(operacionActual, dificultadActual);
                    System.Console.ForegroundColor = System.ConsoleColor.Magenta;
                    System.Console.WriteLine("\n  ¡Hasta pronto, " + jugador + "! ");
                    System.Console.WriteLine("  Tu progreso quedó guardado en:");
                    System.Console.WriteLine("  " + RutaCsvJugador());
                    System.Console.ResetColor();
                    break;
                default:
                    System.Console.WriteLine("  Opción inválida.");
                    Pausa("  Presiona una tecla...");
                    break;
            }
        }
        catch
        {
            System.Console.WriteLine("  Entrada inválida, intente de nuevo.");
            Pausa("  Presiona una tecla...");
        }
    } while (opcion != 5);
}


void NuevaPartida()
{
    operacionActual = 1;
    partidaGuardada = true;
    sumaDesbloqueada = true;
    restaDesbloqueada = false;
    multiDesbloqueada = false;
    divDesbloqueada = false;
    GuardarProgreso(operacionActual, 1);
    SelectorOperacion();
}


void ContinuarPartida()
{
    if (!ExistePartidaGuardada())
    {
        System.Console.WriteLine("  No hay partida guardada para \"" + jugador + "\".");
        System.Console.WriteLine("  Los archivos se guardan en: " + carpetaDatos);
        Pausa("  Presiona una tecla para volver...");
        return;
    }
    CargarProgreso();
    System.Console.ForegroundColor = System.ConsoleColor.Green;
    System.Console.WriteLine("  Partida cargada desde: " + RutaCsvJugador());
    System.Console.ResetColor();
    Pausa("  Presiona una tecla para continuar...");
    SelectorOperacion();
}


void SelectorOperacion()
{
    int op = 0;
    try
    {
        DibujarMarco("ESCOGE OPERACIÓN", System.ConsoleColor.Blue);
        System.Console.WriteLine("  1. Suma " + (sumaDesbloqueada ? "★" : "(BLOQUEADA)"));
        System.Console.WriteLine("  2. Resta " + (restaDesbloqueada ? "★" : "(BLOQUEADA)"));
        System.Console.WriteLine("  3. Multiplicación " + (multiDesbloqueada ? "★" : "(BLOQUEADA)"));
        System.Console.WriteLine("  4. División " + (divDesbloqueada ? "★" : "(BLOQUEADA)"));
        System.Console.WriteLine("  5. Tutorial de una operación");
        System.Console.WriteLine("  6. Volver al menú principal");
        System.Console.Write("  Elige: ");
        op = LeerEntero("");


        if (op == 5) { MenuTutorial(); return; }
        if (op == 6) return;


        if (op == 1) operacionActual = 1;
        else if (op == 2)
        {
            if (!restaDesbloqueada)
            {
                System.Console.ForegroundColor = System.ConsoleColor.Red;
                System.Console.WriteLine("  BLOQUEADA. Completa SUMA al 100% primero.");
                System.Console.ResetColor();
                Pausa("  Presiona una tecla...");
                return;
            }
            operacionActual = 2;
        }
        else if (op == 3)
        {
            if (!multiDesbloqueada)
            {
                System.Console.WriteLine("  BLOQUEADA. Completa RESTA al 100% primero.");
                Pausa("  Presiona una tecla...");
                return;
            }
            operacionActual = 3;
        }
        else if (op == 4)
        {
            if (!divDesbloqueada)
            {
                System.Console.WriteLine("  BLOQUEADA. Completa MULTIPLICACIÓN al 100% primero.");
                Pausa("  Presiona una tecla...");
                return;
            }
            operacionActual = 4;
        }
        else
        {
            System.Console.WriteLine("  Operación inválida.");
            Pausa("  Presiona una tecla...");
            return;
        }
    }
    catch
    {
        System.Console.WriteLine("  Entrada inválida.");
        Pausa("  Presiona una tecla...");
        return;
    }


    SelectorDificultad();
}


void SelectorDificultad()
{
    int dif = 0;
    try
    {
        DibujarMarco("SELECCIONA DIFICULTAD", System.ConsoleColor.Green);
        System.Console.WriteLine("  1. Fácil       (números pequeños, sin tiempo)");
        System.Console.WriteLine("  2. Medio       (números más grandes)");
        System.Console.WriteLine("  3. Difícil     (números grandes + tiempo + fracciones)");
        System.Console.Write("  Elige: ");
        dif = LeerEntero("");


        if (dif < 1 || dif > 3) dif = 1;


        if (dif == 3)
        {
            System.Console.ForegroundColor = System.ConsoleColor.Red;
            System.Console.WriteLine();
            System.Console.WriteLine("  ¡Atención! Modo difícil con tiempo límite:");
            System.Console.WriteLine("  Suma = 6 min | Resta = 6 min | Multiplicación = 10 min | División = 12 min");
            System.Console.WriteLine("  Incluye ejercicios con fracciones. Escribe fracciones como 3/4");
            System.Console.ResetColor();
            Pausa("  Presiona una tecla para comenzar...");
        }
    }
    catch
    {
        System.Console.WriteLine("  Entrada inválida, se usará dificultad fácil.");
        dif = 1;
    }


    dificultadActual = dif;


    switch (operacionActual)
    {
        case 1: MundoSuma(dif); break;
        case 2: MundoResta(dif); break;
        case 3: MundoMultiplicacion(dif); break;
        case 4: MundoDivision(dif); break;
    }


    System.Console.WriteLine();
    System.Console.WriteLine("  Regresando al menú de operaciones...");
    Pausa("  Presiona una tecla...");
    SelectorOperacion();
}


void ActualizarEstadisticas(string prefijo, int dificultad, int intentosPartida, int aciertosPartida)
{
    string clave = prefijo + (dificultad == 1 ? "F" : dificultad == 2 ? "M" : "D");
    intentos[clave] += intentosPartida;
    aciertos[clave] += aciertosPartida;
}


void MundoSuma(int dificultad)
{
    DibujarMarco("MUNDO SUMA", System.ConsoleColor.Yellow);
    var resultado = GenerarYResolver("Suma", dificultad, 15, 6);
    ActualizarEstadisticas("Suma", dificultad, resultado.intentos, resultado.aciertos);


    if (resultado.completado)
    {
        restaDesbloqueada = true;
        operacionActual = 2;
        System.Console.ForegroundColor = System.ConsoleColor.Green;
        System.Console.WriteLine("\n  ★★★ ¡Completaste SUMA al 100%! Se desbloquea RESTA. ★★★");
        System.Console.ResetColor();
    }
    else
        System.Console.WriteLine("\n  No completaste SUMA al 100%. ¡Sigue intentando!");


    GuardarProgreso(operacionActual, dificultad);
}
