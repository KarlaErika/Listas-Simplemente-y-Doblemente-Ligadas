public class NodoDoble
{
    public char Dato;
    public NodoDoble Ant;
    public NodoDoble Sig;

    public NodoDoble(char letra)
    {
        Dato = letra;
        Ant = null;
        Sig = null;
    }
}
