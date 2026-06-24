string jugador = "";
int operacionActual = 0;
int dificultadActual = 0;
bool partidaGuardada = false;
bool sumaDesbloqueada = true;
bool restaDesbloqueada = false;
bool multiDesbloqueada = false;
bool divDesbloqueada = false;

//Parte Kenneth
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