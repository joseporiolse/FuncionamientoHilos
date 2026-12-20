using System;
using System.Threading;

class Sumador
{
    private readonly int[] datos;
    private readonly int ini, fin;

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

        Sumador s1 = new Sumador(datos, 0, 125);
        Sumador s2 = new Sumador(datos, 125, 250);
        Sumador s3 = new Sumador(datos, 250, 375);
        Sumador s4 = new Sumador(datos, 375, 500);
        Sumador s5 = new Sumador(datos, 500, 625);
        Sumador s6 = new Sumador(datos, 625, 750);
        Sumador s7 = new Sumador(datos, 750, 875);
        Sumador s8 = new Sumador(datos, 875, 1000);

        Thread h1 = new Thread(s1.Run);
        Thread h2 = new Thread(s2.Run);
        Thread h3 = new Thread(s3.Run);
        Thread h4 = new Thread(s4.Run);
        Thread h5 = new Thread(s5.Run);
        Thread h6 = new Thread(s6.Run);
        Thread h7 = new Thread(s7.Run);
        Thread h8 = new Thread(s8.Run);

        h1.Start();
        h2.Start();
        h3.Start();
        h4.Start();
        h5.Start();
        h6.Start();
        h7.Start();
        h8.Start();

        h1.Join();
        h2.Join();
        h3.Join();
        h4.Join();
        h5.Join();
        h6.Join();
        h7.Join();
        h8.Join();

        long total = s1.Resultado + s2.Resultado + s3.Resultado + s4.Resultado + s5.Resultado + s6.Resultado + s7.Resultado + s8.Resultado;

        Console.WriteLine("Total: " + total);
    }
}