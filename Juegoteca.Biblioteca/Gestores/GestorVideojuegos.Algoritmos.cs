using Juegoteca.Biblioteca.Modelos;

namespace Juegoteca.Biblioteca.Gestores;

// parte 2 de la clase (rama feature/algoritmos): algoritmos implementados a mano.

public partial class GestorVideojuegos
{
    // ordena EN EL LUGAR la lista recibida, ascendente por HorasJuego.
    public void QuickSort(List<Videojuego> lista)
    {
        ArgumentNullException.ThrowIfNull(lista);
        QuickSort(lista, 0, lista.Count - 1);
    }

    private static void QuickSort(List<Videojuego> lista, int bajo, int alto)
    {
        if (bajo >= alto)
            return;

        int posicionPivote = Particionar(lista, bajo, alto);
        QuickSort(lista, bajo, posicionPivote - 1);
        QuickSort(lista, posicionPivote + 1, alto);
    }

    private static int Particionar(List<Videojuego> lista, int bajo, int alto)
    {
        int pivote = lista[alto].HorasJuego;
        int i = bajo - 1;

        for (int j = bajo; j < alto; j++)
        {
            if (lista[j].HorasJuego <= pivote)
            {
                i++;
                (lista[i], lista[j]) = (lista[j], lista[i]);
            }
        }

        (lista[i + 1], lista[alto]) = (lista[alto], lista[i + 1]);
        return i + 1;
    }

    public List<Videojuego> MergeSort(List<Videojuego> lista) =>
        throw new NotImplementedException("Se implementa en feature/algoritmos.");

    public int BusquedaBinaria(string titulo) =>
        throw new NotImplementedException("Se implementa en feature/algoritmos.");
}
