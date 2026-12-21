using System;

class Trabajador
{
    private readonly BufferTransacciones buffer;
    private readonly Banco banco;

    public Trabajador(BufferTransacciones buffer, Banco banco)
    {
        this.buffer = buffer;
        this.banco = banco;
    }

    public void Run()
    {
        while (true)
        {
            Transaccion t = buffer.Extraer();

            if (t.Cantidad == 0)
                break; //terminamos cuando recibimos el valor de fin

            banco.Transferir(t);
        }
    }
}