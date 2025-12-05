public class Nodo
{
    public int Coef;       // coeficiente
    public int Exp;        // exponente
    public Nodo Siguiente; // enlace al siguiente nodo

    public Nodo(int coef, int exp)
    {
        Coef = coef;
        Exp = exp;
        Siguiente = null;
    }
}
