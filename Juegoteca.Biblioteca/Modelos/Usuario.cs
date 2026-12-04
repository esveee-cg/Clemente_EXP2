namespace Juegoteca.Biblioteca.Modelos;

public class Usuario
{
    public string Nombre { get; }

    // Clave: nombre de la colección. Valor: videojuegos de esa colección.
    public Dictionary<string, List<Videojuego>> Colecciones { get; } =
        new(StringComparer.OrdinalIgnoreCase);

    public Usuario(string nombre)
    {
        Nombre = nombre ?? throw new ArgumentNullException(nameof(nombre));
    }

    public void CrearColeccion(string nombre)
    {
        if (Colecciones.ContainsKey(nombre))
            throw new InvalidOperationException($"La colección '{nombre}' ya existe.");

        Colecciones[nombre] = new List<Videojuego>();
    }
}
