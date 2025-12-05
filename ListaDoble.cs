using System;

public class ListaDoble
{
    public NodoDoble Inicio;

    // Insertar en orden alfabético
    public void InsertarOrdenado(char letra)
    {
        NodoDoble nuevo = new NodoDoble(letra);

        if (Inicio == null)
        {
            Inicio = nuevo;
            return;
        }

        NodoDoble aux = Inicio;

        while (aux != null && aux.Dato <= letra)
        {
            if (aux.Sig == null) break;
            aux = aux.Sig;
        }

        // Insertar al inicio
        if (aux == Inicio && letra < aux.Dato)
        {
            nuevo.Sig = Inicio;
            Inicio.Ant = nuevo;
            Inicio = nuevo;
        }
        // Insertar al final
        else if (aux.Sig == null && letra >= aux.Dato)
        {
            aux.Sig = nuevo;
            nuevo.Ant = aux;
        }
        // Insertar en medio
        else
        {
            nuevo.Ant = aux.Ant;
            nuevo.Sig = aux;
            aux.Ant.Sig = nuevo;
            aux.Ant = nuevo;
        }
    }

    // Mostrar lista completa
    public void Mostrar()
    {
        NodoDoble aux = Inicio;

        while (aux != null)
        {
            Console.Write(aux.Dato + " ");
            aux = aux.Sig;
        }
        Console.WriteLine();
    }
}
