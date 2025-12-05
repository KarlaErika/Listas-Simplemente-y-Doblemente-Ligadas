using System;

public class Polinomio
{
    public Nodo Inicio;

    // Insertar término al final
    public void InsertarTermino(int coef, int exp)
    {
        Nodo nuevo = new Nodo(coef, exp);

        if (Inicio == null)
        {
            Inicio = nuevo;
        }
        else
        {
            Nodo aux = Inicio;
            while (aux.Siguiente != null)
                aux = aux.Siguiente;

            aux.Siguiente = nuevo;
        }
    }

    // Mostrar polinomio en pantalla
    public void Mostrar()
    {
        Nodo aux = Inicio;
        while (aux != null)
        {
            Console.Write($"{aux.Coef}x^{aux.Exp}");
            if (aux.Siguiente != null) Console.Write(" + ");
            aux = aux.Siguiente;
        }
        Console.WriteLine();
    }

    // Evaluar polinomio para un valor de x
    public double Evaluar(double x)
    {
        double resultado = 0;
        Nodo aux = Inicio;

        while (aux != null)
        {
            resultado += aux.Coef * Math.Pow(x, aux.Exp);
            aux = aux.Siguiente;
        }

        return resultado;
    }

    // Crear una nueva lista para la derivada del polinomio
    public Polinomio Derivar()
    {
        Polinomio derivada = new Polinomio();
        Nodo aux = Inicio;

        while (aux != null)
        {
            if (aux.Exp > 0)
            {
                derivada.InsertarTermino(aux.Coef * aux.Exp, aux.Exp - 1);
            }
            aux = aux.Siguiente;
        }

        return derivada;
    }
}
