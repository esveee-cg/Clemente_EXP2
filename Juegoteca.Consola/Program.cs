using System.Text;
using Juegoteca.Biblioteca.Gestores;
using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Biblioteca.Servicios;

Console.OutputEncoding = Encoding.UTF8;

var gestor = new GestorVideojuegos();
var exportador = new ExportadorTxt();
var servicio = new ServicioVideojuegos(gestor, exportador);

gestor.AgregarJuego(new Videojuego("Celeste", "Maddy Makes Games", 8));
gestor.AgregarJuego(new Videojuego("Hollow Knight", "Team Cherry", 40));
gestor.AgregarJuego(new Videojuego("Minecraft", "Mojang", 100));
gestor.AgregarJuego(new Videojuego("Tetris", "The Tetris Company", 5));
gestor.AgregarJuego(new Videojuego("Portal 2", "Valve", 10));
gestor.AgregarJuego(new Videojuego("Stardew Valley", "ConcernedApe", 60));
gestor.AgregarJuego(new Videojuego("Hades", "Supergiant", 25));
gestor.AgregarJuego(new Videojuego("Zelda: BOTW", "Nintendo", 120));

Console.WriteLine("Bienvenido al Sistema de Gestión de Videojuegos");
Console.WriteLine();

// 2. Registro de usuario 
Console.WriteLine("    REGISTRO DE USUARIO    ");
string nombreUsuario = LeerTextoNoVacio("Ingrese su nombre de usuario: ");
var usuario = servicio.RegistrarUsuario(nombreUsuario);
Console.WriteLine($"Usuario '{usuario.Nombre}' registrado. ¡Bienvenido/a, {usuario.Nombre}!");

// Creación de la colección inicial
string coleccionActual = "";
while (coleccionActual == "")
{
    string nombreColeccion = LeerTextoNoVacio("Nombre de su primera colección: ");
    try
    {
        usuario.CrearColeccion(nombreColeccion);
        coleccionActual = nombreColeccion;
        Console.WriteLine($"Colección '{nombreColeccion}' creada exitosamente.");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine(ex.Message);
    }
}

// Funciones locales 
static string LeerTextoNoVacio(string mensaje)
{
    while (true)
    {
        Console.Write(mensaje);
        string texto = (Console.ReadLine() ?? "").Trim();
        if (texto != "")
            return texto;
        Console.WriteLine("El valor no puede estar vacío.");
    }
}
