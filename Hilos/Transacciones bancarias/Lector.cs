using System;

class Lector
{
    private readonly BufferTransacciones buffer;

    public Lector(BufferTransacciones buffer)
    {
        this.buffer = buffer;
    }

    public void Run()
    {
        Random random = new Random();

        for (int i = 0; i < 200; i++)
        {
            int origen = random.Next(0, 5);
            int destino = random.Next(0, 5);

            while (origen == destino) //evitamos que las cuentas sean iguales
            {
                destino = random.Next(0, 5);
            }

            int cantidad = random.Next(1, 601); //cantidad entre 1 y 600

            Transaccion t = new Transaccion(origen, destino, cantidad);

            buffer.Almacenar(t);
        }

        for (int i = 0; i < 3; i++)
        {
            buffer.Almacenar(new Transaccion(0, 0, 0)); //avisamos del fin a cada trabajador
        }
    }
}