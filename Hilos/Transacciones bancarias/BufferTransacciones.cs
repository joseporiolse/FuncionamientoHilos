using System;
using System.Threading;

class BufferTransacciones
{
    private readonly Transaccion[] datos;
    private int sigEnt, sigSal, ocupados;
    private readonly object cerrojo = new object();

    public BufferTransacciones(int tam)
    {
        datos = new Transaccion[tam];
    }

    public void Almacenar(Transaccion t)
    {
        lock (cerrojo)
        {
            while (ocupados == datos.Length)
                Monitor.Wait(cerrojo); //esperamos si la cola esta llena

            datos[sigEnt] = t;
            sigEnt = (sigEnt + 1) % datos.Length;
            ocupados++;

            Monitor.PulseAll(cerrojo); //avisamos a los hilos que esperan
        }
    }

    public Transaccion Extraer()
    {
        lock (cerrojo)
        {
            while (ocupados == 0)
                Monitor.Wait(cerrojo); //esperamos si la cola esta vacia

            Transaccion t = datos[sigSal];
            sigSal = (sigSal + 1) % datos.Length;
            ocupados--;

            Monitor.PulseAll(cerrojo); //avisamos de que hay un hueco libre

            return t;
        }
    }
}