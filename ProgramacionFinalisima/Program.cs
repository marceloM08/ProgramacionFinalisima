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
