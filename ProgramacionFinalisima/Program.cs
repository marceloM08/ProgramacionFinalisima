string jugador = "";
int operacionActual = 0;
int dificultadActual = 0;
bool partidaGuardada = false;
bool sumaDesbloqueada = true;
bool restaDesbloqueada = false;
bool multiDesbloqueada = false;
bool divDesbloqueada = false;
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