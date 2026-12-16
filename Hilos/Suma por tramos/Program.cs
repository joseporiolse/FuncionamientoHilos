using System;
using System.Threading;

class Sumador
{
    private readonly int[] datos;
    private readonly int ini, fin;          // tramo [ini, fin)

    public long Resultado { get; private set; }

    public Sumador(int[] datos, int ini, int fin)
    {
        this.datos = datos;
        this.ini = ini;
        this.fin = fin;
    }

    public void Run()
    {
        Resultado = 0;
        for (int i = ini; i < fin; i++)
        {
            Resultado += datos[i];
        }
    }
}

class Ej3
{
    static void Main()
    {
        int[] datos = new int[1000];
        for (int i = 0; i < datos.Length; i++)
        {
            datos[i] = i + 1;
        }
    }
}
