using System;

class Program
{
    static void Main()
    {
        ListaDoble lista = new ListaDoble();

        Console.WriteLine("Ingresa una palabra en minúsculas:");
        string palabra = Console.ReadLine();

        foreach (char c in palabra)
        {
            if (char.IsLetter(c)) // ignora espacios, números o símbolos
                lista.InsertarOrdenado(c);
        }

        Console.WriteLine("\nResultado ordenado:");
        lista.Mostrar();
    }
}
