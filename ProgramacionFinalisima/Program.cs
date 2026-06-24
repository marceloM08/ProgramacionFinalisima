string jugador = "";
int operacionActual = 0;
int dificultadActual = 0;
bool partidaGuardada = false;
bool sumaDesbloqueada = true;
bool restaDesbloqueada = false;
bool multiDesbloqueada = false;
bool divDesbloqueada = false;

System.Collections.Generic.Dictionary<string, int> intentos = new System.Collections.Generic.Dictionary<string, int>();
System.Collections.Generic.Dictionary<string, int> aciertos = new System.Collections.Generic.Dictionary<string, int>();

string carpetaDatos = "";

void InicializarEstadisticas()
{
    intentos["SumaF"] = 0; intentos["SumaM"] = 0; intentos["SumaD"] = 0;
    intentos["RestaF"] = 0; intentos["RestaM"] = 0; intentos["RestaD"] = 0;
    intentos["MultiF"] = 0; intentos["MultiM"] = 0; intentos["MultiD"] = 0;
    intentos["DivF"] = 0; intentos["DivM"] = 0; intentos["DivD"] = 0;

    aciertos["SumaF"] = 0; aciertos["SumaM"] = 0; aciertos["SumaD"] = 0;
    aciertos["RestaF"] = 0; aciertos["RestaM"] = 0; aciertos["RestaD"] = 0;
    aciertos["MultiF"] = 0; aciertos["MultiM"] = 0; aciertos["MultiD"] = 0;
    aciertos["DivF"] = 0; aciertos["DivM"] = 0; aciertos["DivD"] = 0;
}

void PrepararCarpetaDatos()
{
    carpetaDatos = System.IO.Path.Combine(System.Environment.CurrentDirectory, "datos");
    if (!System.IO.Directory.Exists(carpetaDatos))
        System.IO.Directory.CreateDirectory(carpetaDatos);
}

string NombreArchivoSeguro(string nombre)
{
    string limpio = nombre.Trim();
    if (limpio.Length == 0) limpio = "Jugador";
    foreach (char c in System.IO.Path.GetInvalidFileNameChars())
        limpio = limpio.Replace(c, '_');
    return limpio;
}

string RutaCsvJugador()
{
    PrepararCarpetaDatos();
    return System.IO.Path.Combine(carpetaDatos, NombreArchivoSeguro(jugador) + ".csv");
}

bool ExistePartidaGuardada()
{
    return System.IO.File.Exists(RutaCsvJugador());
}

void Pausa(string mensaje)
{
    System.Console.ForegroundColor = System.ConsoleColor.DarkGray;
    System.Console.WriteLine(mensaje);
    System.Console.ResetColor();
    System.Console.ReadKey(true);
}

void DibujarMarco(string titulo, System.ConsoleColor color)
{
    System.Console.Clear();
    System.Console.ForegroundColor = color;
    System.Console.WriteLine("╔══════════════════════════════════════════════╗");
    System.Console.WriteLine("║  ★  " + titulo.PadRight(40) + "  ★  ║");
    System.Console.WriteLine("╚══════════════════════════════════════════════╝");
    System.Console.ResetColor();
    System.Console.WriteLine();
}

void MostrarBanner()
{
    System.Console.Clear();
    System.Console.ForegroundColor = System.ConsoleColor.Magenta;
    System.Console.WriteLine(@"
    ♥ ♦ ♣ ♠  APRENDE MATEMÁTICAS EN C#  ♠ ♣ ♦ ♥
    ═══════════════════════════════════════════
         ¡Diviértete mientras aprendes!
    ");
    System.Console.ResetColor();
}

void BarraProgreso(int actual, int total)
{
    int llenos = (actual * 20) / total;
    System.Console.Write("Progreso: [");
    System.Console.ForegroundColor = System.ConsoleColor.Green;
    for (int i = 0; i < llenos; i++) System.Console.Write("█");
    System.Console.ForegroundColor = System.ConsoleColor.DarkGray;
    for (int i = llenos; i < 20; i++) System.Console.Write("░");
    System.Console.ResetColor();
    System.Console.WriteLine("] " + actual + "/" + total);
}

int LeerEntero(string mensaje)
{
    if (mensaje.Length > 0)
        System.Console.Write(mensaje);
    string? texto = System.Console.ReadLine();
    if (texto == null || texto.Trim().Length == 0)
        throw new System.Exception("Entrada vacía");
    return int.Parse(texto.Trim());
}

int Mcd(int a, int b)
{
    a = System.Math.Abs(a);
    b = System.Math.Abs(b);
    while (b != 0)
    {
        int t = b;
        b = a % b;
        a = t;
    }
    return a == 0 ? 1 : a;
}

void SimplificarFraccion(int num, int den, out int n, out int d)
{
    int g = Mcd(num, den);
    n = num / g;
    d = den / g;
    if (d < 0) { n = -n; d = -d; }
}

bool CompararFraccion(int n1, int d1, int n2, int d2)
{
    return (long)n1 * d2 == (long)n2 * d1;
}

bool IntentarParsearFraccion(string entrada, out int num, out int den)
{
    num = 0;
    den = 1;
    entrada = entrada.Trim().Replace(" ", "");
    if (entrada.Contains("/"))
    {
        string[] partes = entrada.Split('/');
        if (partes.Length != 2) return false;
        num = int.Parse(partes[0]);
        den = int.Parse(partes[1]);
        return den != 0;
    }
    num = int.Parse(entrada);
    den = 1;
    return true;
}

string ObtenerTip(string operacion)
{
    switch (operacion)
    {
        case "Suma":
            return "Tip: Imagina que juntas caramelos. Cuenta desde el número más grande.";
        case "Resta":
            return "Tip: Piensa cuánto falta para llegar. Puedes usar tus dedos.";
        case "Multiplicación":
            return "Tip: La multiplicación es sumar el mismo número varias veces.";
        case "División":
            return "Tip: Reparte en grupos iguales. ¿Cuántos caben en cada grupo?";
        case "Fracciones":
            return "Tip: Si el denominador es igual, solo suma o resta los numeradores.";
        default:
            return "Tip: Lee despacio, respira y vuelve a intentarlo. ¡Tú puedes!";
    }
}

void MenuTutorial()
{
    int opcion = 0;
    do
    {
        DibujarMarco("TUTORIAL INTERACTIVO", System.ConsoleColor.Cyan);
        System.Console.WriteLine("  Elige qué operación quieres aprender:");
        System.Console.WriteLine();
        System.Console.WriteLine("  1. Suma          (+)");
        System.Console.WriteLine("  2. Resta         (-)");
        System.Console.WriteLine("  3. Multiplicación (*)");
        System.Console.WriteLine("  4. División      (/)");
        System.Console.WriteLine("  5. Fracciones");
        System.Console.WriteLine("  6. Volver al menú principal");
        System.Console.WriteLine();
        System.Console.Write("  Elige: ");

        try
        {
            opcion = LeerEntero("");
            switch (opcion)
            {
                case 1: TutorialSuma(); break;
                case 2: TutorialResta(); break;
                case 3: TutorialMultiplicacion(); break;
                case 4: TutorialDivision(); break;
                case 5: TutorialFracciones(); break;
                case 6: break;
                default:
                    System.Console.ForegroundColor = System.ConsoleColor.Red;
                    System.Console.WriteLine("  Opción inválida.");
                    System.Console.ResetColor();
                    Pausa("  Presiona una tecla...");
                    break;
            }
        }
        catch
        {
            System.Console.WriteLine("  Entrada inválida.");
            Pausa("  Presiona una tecla...");
        }
    } while (opcion != 6);
}

void TutorialSuma()
{
    DibujarMarco("TUTORIAL: SUMA", System.ConsoleColor.Yellow);
    System.Console.WriteLine("  La SUMA es juntar cantidades.");
    System.Console.WriteLine("  Ejemplo: 3 + 2 = 5  (tres caramelos + dos = cinco)");
    System.Console.WriteLine();
    System.Console.ForegroundColor = System.ConsoleColor.Green;
    System.Console.WriteLine("  ★ Truco: Empieza contando desde el número más grande.");
    System.Console.ResetColor();
    System.Console.WriteLine();
    System.Console.WriteLine("  Mini práctica: 4 + 3 = ?");
    try
    {
        int r = LeerEntero("  Tu respuesta: ");
        if (r == 7)
        {
            System.Console.ForegroundColor = System.ConsoleColor.Green;
            System.Console.WriteLine("  ¡Genial! ★★★");
        }
        else
        {
            System.Console.ForegroundColor = System.ConsoleColor.Yellow;
            System.Console.WriteLine("  Casi: la respuesta es 7. ¡Sigue practicando!");
        }
        System.Console.ResetColor();
    }
    catch { System.Console.WriteLine("  Escribe un número entero."); }
    Pausa("\n  Presiona una tecla para volver...");
}

void TutorialResta()
{
    DibujarMarco("TUTORIAL: RESTA", System.ConsoleColor.Yellow);
    System.Console.WriteLine("  La RESTA es quitar o comparar cantidades.");
    System.Console.WriteLine("  Ejemplo: 8 - 3 = 5  (de ocho quitas tres y quedan cinco)");
    System.Console.WriteLine();
    System.Console.ForegroundColor = System.ConsoleColor.Green;
    System.Console.WriteLine("  ★ Truco: ¿Cuánto falta para llegar al número grande?");
    System.Console.ResetColor();
    System.Console.WriteLine();
    System.Console.WriteLine("  Mini práctica: 9 - 4 = ?");
    try
    {
        int r = LeerEntero("  Tu respuesta: ");
        if (r == 5)
            System.Console.WriteLine("  ¡Excelente! ★★★");
        else
            System.Console.WriteLine("  La respuesta es 5. ¡Inténtalo otra vez!");
    }
    catch { System.Console.WriteLine("  Escribe un número entero."); }
    Pausa("\n  Presiona una tecla para volver...");
}

void TutorialMultiplicacion()
{
    DibujarMarco("TUTORIAL: MULTIPLICACIÓN", System.ConsoleColor.Yellow);
    System.Console.WriteLine("  MULTIPLICAR es sumar el mismo número varias veces.");
    System.Console.WriteLine("  Ejemplo: 3 x 4 = 3 + 3 + 3 + 3 = 12");
    System.Console.WriteLine();
    System.Console.WriteLine("  Mini práctica: 5 x 2 = ?");
    try
    {
        int r = LeerEntero("  Tu respuesta: ");
        if (r == 10)
            System.Console.WriteLine("  ¡Muy bien! ★★★");
        else
            System.Console.WriteLine("  La respuesta es 10.");
    }
    catch { System.Console.WriteLine("  Escribe un número entero."); }
    Pausa("\n  Presiona una tecla para volver...");
}

void TutorialDivision()
{
    DibujarMarco("TUTORIAL: DIVISIÓN", System.ConsoleColor.Yellow);
    System.Console.WriteLine("  DIVIDIR es repartir en grupos iguales.");
    System.Console.WriteLine("  Ejemplo: 12 ÷ 3 = 4  (12 repartidos en 3 grupos = 4 en cada uno)");
    System.Console.WriteLine();
    System.Console.WriteLine("  Mini práctica: 15 ÷ 3 = ?");
    try
    {
        int r = LeerEntero("  Tu respuesta: ");
        if (r == 5)
            System.Console.WriteLine("  ¡Perfecto! ★★★");
        else
            System.Console.WriteLine("  La respuesta es 5.");
    }
    catch { System.Console.WriteLine("  Escribe un número entero."); }
    Pausa("\n  Presiona una tecla para volver...");
}

void TutorialFracciones()
{
    DibujarMarco("TUTORIAL: FRACCIONES", System.ConsoleColor.Yellow);
    System.Console.WriteLine("  Una fracción es una parte de un entero.");
    System.Console.WriteLine("  1/2 = la mitad    |    1/4 = un cuarto");
    System.Console.WriteLine("  Si el denominador es igual, suma los numeradores:");
    System.Console.WriteLine("  1/4 + 2/4 = 3/4");
    System.Console.WriteLine();
    System.Console.WriteLine();
    System.Console.WriteLine("  Mini práctica: 1/5 + 2/5 = ? (escribe como 1/3)");
    string? entrada = System.Console.ReadLine();
    if (entrada != null && (entrada.Trim() == "3/5" || entrada.Trim() == "3 / 5"))
        System.Console.WriteLine("  ¡Correcto! :)");
    else
        System.Console.WriteLine("  La respuesta es 3/5.");
    Pausa("\n  Presiona una tecla para volver...");
}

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

void MundoResta(int dificultad)
{
    DibujarMarco("MUNDO RESTA", System.ConsoleColor.Yellow);
    var resultado = GenerarYResolver("Resta", dificultad, 15, 6);
    ActualizarEstadisticas("Resta", dificultad, resultado.intentos, resultado.aciertos);

    if (resultado.completado)
    {
        multiDesbloqueada = true;
        operacionActual = 3;
        System.Console.ForegroundColor = System.ConsoleColor.Green;
        System.Console.WriteLine("\n  ★★★ ¡Completaste RESTA al 100%! Se desbloquea MULTIPLICACIÓN. ★★★");
        System.Console.ResetColor();
    }
    else
        System.Console.WriteLine("\n  No completaste RESTA al 100%.");

    GuardarProgreso(operacionActual, dificultad);
}

void MundoMultiplicacion(int dificultad)
{
    DibujarMarco("MUNDO MULTIPLICACIÓN", System.ConsoleColor.Yellow);
    var resultado = GenerarYResolver("Multiplicación", dificultad, 15, 10);
    ActualizarEstadisticas("Multi", dificultad, resultado.intentos, resultado.aciertos);

    if (resultado.completado)
    {
        divDesbloqueada = true;
        operacionActual = 4;
        System.Console.ForegroundColor = System.ConsoleColor.Green;
        System.Console.WriteLine("\n  ★★★ ¡Completaste MULTIPLICACIÓN al 100%! Se desbloquea DIVISIÓN. ★★★");
        System.Console.ResetColor();
    }
    else
        System.Console.WriteLine("\n  No completaste MULTIPLICACIÓN al 100%.");

    GuardarProgreso(operacionActual, dificultad);
}

void MundoDivision(int dificultad)
{
    DibujarMarco("MUNDO DIVISIÓN", System.ConsoleColor.Yellow);
    var resultado = GenerarYResolver("División", dificultad, 15, 12);
    ActualizarEstadisticas("Div", dificultad, resultado.intentos, resultado.aciertos);

    if (resultado.completado)
    {
        System.Console.ForegroundColor = System.ConsoleColor.Magenta;
        System.Console.WriteLine("\n  ★★★ ¡FELICITACIONES! Completaste todo el juego. Eres un maestro. ★★★");
        System.Console.ResetColor();
    }
    else
        System.Console.WriteLine("\n  No completaste DIVISIÓN al 100%.");

    GuardarProgreso(operacionActual, dificultad);
}

Ejercicio CrearEjercicioFraccion(System.Random rnd, string operacion)
{
    int[] dens = { 2, 3, 4, 5, 6, 8, 10 };
    int den = dens[rnd.Next(0, dens.Length)];
    int n1 = rnd.Next(1, den);
    int n2 = rnd.Next(1, den);
    Ejercicio ej = new Ejercicio();
    ej.EsFraccion = true;
    ej.Operacion = operacion;
    ej.Denominador1 = den;
    ej.Denominador2 = den;
    ej.Numero1 = n1;
    ej.Numero2 = n2;

    if (operacion == "Suma")
    {
        ej.Simbolo = "+";
        ej.ResultadoNum = n1 + n2;
        ej.ResultadoDen = den;
        ej.TextoPregunta = n1 + "/" + den + " + " + n2 + "/" + den + " = ";
    }
    else if (operacion == "Resta")
    {
        if (n1 < n2) { int t = n1; n1 = n2; n2 = t; ej.Numero1 = n1; ej.Numero2 = n2; }
        ej.Simbolo = "-";
        ej.ResultadoNum = n1 - n2;
        ej.ResultadoDen = den;
        ej.TextoPregunta = n1 + "/" + den + " - " + n2 + "/" + den + " = ";
    }
    else
    {
        ej.Simbolo = "+";
        ej.ResultadoNum = n1 + n2;
        ej.ResultadoDen = den;
        ej.TextoPregunta = n1 + "/" + den + " + " + n2 + "/" + den + " = ";
    }

    SimplificarFraccion(ej.ResultadoNum, ej.ResultadoDen, out ej.ResultadoNum, out ej.ResultadoDen);
    ej.Resultado = ej.ResultadoNum;
    return ej;
}

Ejercicio CrearEjercicioEntero(System.Random rnd, string operacion, int dificultad)
{
    Ejercicio ej = new Ejercicio();
    ej.EsFraccion = false;
    ej.Operacion = operacion;
    ej.Simbolo = SimboloOperacion(operacion);

    int a = 0, b = 0;
    if (dificultad == 1) { a = rnd.Next(1, 51); b = rnd.Next(1, 51); }
    else if (dificultad == 2) { a = rnd.Next(50, 201); b = rnd.Next(50, 201); }
    else { a = rnd.Next(200, 501); b = rnd.Next(200, 501); }

    ej.Numero1 = a;
    ej.Numero2 = b;

    switch (operacion)
    {
        case "Suma":
            ej.Resultado = a + b;
            ej.TextoPregunta = a + " + " + b + " = ";
            break;
        case "Resta":
            if (a < b) { int t = a; a = b; b = t; ej.Numero1 = a; ej.Numero2 = b; }
            ej.Resultado = a - b;
            ej.TextoPregunta = a + " - " + b + " = ";
            break;
        case "Multiplicación":
            ej.Resultado = a * b;
            ej.TextoPregunta = a + " * " + b + " = ";
            break;
        case "División":
            b = rnd.Next(1, 21);
            a = b * rnd.Next(1, 21);
            ej.Numero1 = a;
            ej.Numero2 = b;
            ej.Resultado = a / b;
            ej.TextoPregunta = a + " / " + b + " = ";
            break;
    }

    return ej;
}

(int intentos, int aciertos, bool completado) GenerarYResolver(string operacion, int dificultad, int cantidad, int minutos)
{
    System.Random rnd = new System.Random();
    System.DateTime inicio = System.DateTime.Now;
    System.TimeSpan limite = System.TimeSpan.FromMinutes(minutos);

    int totalIntentos = 0;
    int totalAciertos = 0;
    int fallosSeguidos = 0;
    int cantidadFracciones = (dificultad == 3 && (operacion == "Suma" || operacion == "Resta")) ? 4 : 0;

    for (int i = 0; i < cantidad; i++)
    {
        if (dificultad == 3 && System.DateTime.Now - inicio > limite)
        {
            System.Console.ForegroundColor = System.ConsoleColor.Red;
            System.Console.WriteLine("\n  ⏰ ¡Se acabó el tiempo!");
            System.Console.ResetColor();
            return (totalIntentos, totalAciertos, false);
        }

        System.Console.WriteLine();
        BarraProgreso(i, cantidad);

        bool usarFraccion = cantidadFracciones > 0 && i >= cantidad - cantidadFracciones;
        Ejercicio ej = usarFraccion
            ? CrearEjercicioFraccion(rnd, operacion)
            : CrearEjercicioEntero(rnd, operacion, dificultad);

        if (usarFraccion)
        {
            System.Console.ForegroundColor = System.ConsoleColor.Cyan;
            System.Console.Write("  [Fracción] ");
            System.Console.ResetColor();
        }

        System.Console.Write("  " + ej.TextoPregunta);

        string? entrada = System.Console.ReadLine();
        if (entrada != null && entrada.Trim().ToLower() == "salir")
        {
            System.Console.WriteLine("  Volviendo al menú...");
            return (totalIntentos, totalAciertos, false);
        }

        totalIntentos++;

        try
        {
            bool correcto = false;

            if (ej.EsFraccion)
            {
                int rn, rd;
                if (IntentarParsearFraccion(entrada ?? "", out rn, out rd))
                    correcto = CompararFraccion(rn, rd, ej.ResultadoNum, ej.ResultadoDen);
                else
                    throw new System.Exception("formato");
            }
            else
            {
                int respuesta = int.Parse((entrada ?? "").Trim());
                correcto = respuesta == ej.Resultado;
            }

            if (correcto)
            {
                fallosSeguidos = 0;
                totalAciertos++;
                System.Console.ForegroundColor = System.ConsoleColor.Green;
                System.Console.WriteLine("  ★ ¡Correcto! ★");
                System.Console.ResetColor();
            }
            else
            {
                fallosSeguidos++;
                System.Console.ForegroundColor = System.ConsoleColor.Red;
                if (ej.EsFraccion)
                    System.Console.WriteLine("  Incorrecto. Era " + ej.ResultadoNum + "/" + ej.ResultadoDen);
                else
                    System.Console.WriteLine("  Incorrecto. Era " + ej.Resultado);
                System.Console.ResetColor();

                if (fallosSeguidos >= 5)
                {
                    System.Console.ForegroundColor = System.ConsoleColor.Yellow;
                    System.Console.WriteLine();
                    System.Console.WriteLine("  💡 " + ObtenerTip(ej.EsFraccion ? "Fracciones" : operacion));
                    System.Console.ResetColor();
                    fallosSeguidos = 0;
                }
            }
        }
        catch
        {
            fallosSeguidos++;
            System.Console.WriteLine("  Entrada inválida." + (ej.EsFraccion ? " Usa formato 3/4" : ""));
            if (fallosSeguidos >= 5)
            {
                System.Console.ForegroundColor = System.ConsoleColor.Yellow;
                System.Console.WriteLine("  💡 " + ObtenerTip(ej.EsFraccion ? "Fracciones" : operacion));
                System.Console.ResetColor();
                fallosSeguidos = 0;
            }
        }
    }

    bool completado = totalAciertos == cantidad;
    if (completado)
    {
        System.Console.ForegroundColor = System.ConsoleColor.Green;
        System.Console.WriteLine("\n  ★★★ ¡100% de precisión! ¡Eres increíble! ★★★");
        System.Console.ResetColor();
    }

    return (totalIntentos, totalAciertos, completado);
}

string SimboloOperacion(string op)
{
    switch (op)
    {
        case "Suma": return "+";
        case "Resta": return "-";
        case "Multiplicación": return "*";
        case "División": return "/";
        default: return "?";
    }
}

void MostrarEstadisticas()
{
    DibujarMarco("ESTADÍSTICAS — " + jugador, System.ConsoleColor.Magenta);
    System.Console.WriteLine("  Archivo de datos: " + RutaCsvJugador());
    System.Console.WriteLine();
    string[] mundos = { "Suma", "Resta", "Multi", "Div" };
    string[] nombres = { "SUMA", "RESTA", "MULTIPLICACIÓN", "DIVISIÓN" };
    string[] letras = { "F", "M", "D" };
    string[] difs = { "Fácil", "Medio", "Difícil" };

    for (int m = 0; m < mundos.Length; m++)
    {
        System.Console.ForegroundColor = System.ConsoleColor.Cyan;
        System.Console.WriteLine("  === " + nombres[m] + " ===");
        System.Console.ResetColor();
        for (int d = 0; d < 3; d++)
        {
            string clave = mundos[m] + letras[d];
            int ti = intentos.ContainsKey(clave) ? intentos[clave] : 0;
            int ac = aciertos.ContainsKey(clave) ? aciertos[clave] : 0;
            double pct = ti > 0 ? (ac * 100.0 / ti) : 0;
            System.Console.WriteLine("    " + difs[d] + ": " + ac + "/" + ti + " (" + pct.ToString("0.0") + "%)");
        }
        System.Console.WriteLine();
    }
    Pausa("  Presiona una tecla para volver...");
}

void GuardarProgreso(int operacion, int dificultad)
{
    operacionActual = operacion;
    dificultadActual = dificultad;
    string ruta = RutaCsvJugador();
    System.IO.StreamWriter archivo = new System.IO.StreamWriter(ruta, false, System.Text.Encoding.UTF8);

    archivo.WriteLine("jugador," + jugador);
    archivo.WriteLine("operacion," + operacion);
    archivo.WriteLine("dificultad," + dificultad);
    archivo.WriteLine("resta_desbloqueada," + (restaDesbloqueada ? "1" : "0"));
    archivo.WriteLine("multi_desbloqueada," + (multiDesbloqueada ? "1" : "0"));
    archivo.WriteLine("div_desbloqueada," + (divDesbloqueada ? "1" : "0"));
    archivo.WriteLine("tipo,intentos,aciertos");

    string[] claves = {
        "SumaF", "SumaM", "SumaD",
        "RestaF", "RestaM", "RestaD",
        "MultiF", "MultiM", "MultiD",
        "DivF", "DivM", "DivD"
    };

    for (int i = 0; i < claves.Length; i++)
    {
        string clave = claves[i];
        int ti = intentos.ContainsKey(clave) ? intentos[clave] : 0;
        int ac = aciertos.ContainsKey(clave) ? aciertos[clave] : 0;
        archivo.WriteLine(clave + "," + ti + "," + ac);
    }

    archivo.Close();
    partidaGuardada = true;

    System.Console.ForegroundColor = System.ConsoleColor.DarkGreen;
    System.Console.WriteLine("  [Guardado] " + ruta);
    System.Console.ResetColor();
}

void CargarProgreso()
{
    string ruta = RutaCsvJugador();
    if (!System.IO.File.Exists(ruta))
        return;

    InicializarEstadisticas();

    System.IO.StreamReader archivo = new System.IO.StreamReader(ruta, System.Text.Encoding.UTF8);
    string? linea;
    bool leyendoEstadisticas = false;

    while ((linea = archivo.ReadLine()) != null)
    {
        if (linea.Trim().Length == 0) continue;

        if (linea.StartsWith("tipo,intentos,aciertos"))
        {
            leyendoEstadisticas = true;
            continue;
        }

        if (!leyendoEstadisticas)
        {
            string[] partes = linea.Split(',');
            if (partes.Length < 2) continue;

            if (partes[0] == "jugador") jugador = partes[1];
            else if (partes[0] == "operacion") operacionActual = int.Parse(partes[1]);
            else if (partes[0] == "dificultad") dificultadActual = int.Parse(partes[1]);
            else if (partes[0] == "resta_desbloqueada") restaDesbloqueada = partes[1] == "1";
            else if (partes[0] == "multi_desbloqueada") multiDesbloqueada = partes[1] == "1";
            else if (partes[0] == "div_desbloqueada") divDesbloqueada = partes[1] == "1";
        }
        else
        {
            string[] partes = linea.Split(',');
            if (partes.Length >= 3)
            {
                intentos[partes[0]] = int.Parse(partes[1]);
                aciertos[partes[0]] = int.Parse(partes[2]);
            }
        }
    }

    archivo.Close();
    partidaGuardada = true;
}

MenuInicial();

struct Ejercicio
{
    public int Numero1;
    public int Numero2;
    public int Resultado;
    public int Denominador1;
    public int Denominador2;
    public int ResultadoNum;
    public int ResultadoDen;
    public string Operacion;
    public string Simbolo;
    public bool EsFraccion;
    public string TextoPregunta;
}
