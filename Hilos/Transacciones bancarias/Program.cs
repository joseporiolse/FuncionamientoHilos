using System;
using System.Threading;

class Ej9
{
    static void Main()
    {
        Banco banco = new Banco();
        BufferTransacciones buffer = new BufferTransacciones(10);

        Lector lector = new Lector(buffer);
        Thread prod = new Thread(lector.Run);

        Thread[] trabajadores = new Thread[3];

        for (int i = 0; i < 3; i++)
        {
            Trabajador trabajador = new Trabajador(buffer, banco);
            trabajadores[i] = new Thread(trabajador.Run);
        }

        prod.Start(); //iniciamos el lector

        foreach (Thread t in trabajadores)
            t.Start(); //iniciamos los trabajadores

        prod.Join();

        foreach (Thread t in trabajadores)
            t.Join(); //esperamos a que terminen los trabajadores

        int total = 0;

        for (int i = 0; i < banco.Cuentas.Length; i++)
        {
            Console.WriteLine($"Cuenta {i + 1}: {banco.Cuentas[i].Saldo} euros");

            total += banco.Cuentas[i].Saldo;
        }

        Console.WriteLine($"Saldo total: {total}");
        Console.WriteLine($"Transferencias aplicadas: {banco.Aplicadas}");
        Console.WriteLine($"Transferencias rechazadas: {banco.Rechazadas}");
        Console.WriteLine($"Total transferencias: {banco.Aplicadas + banco.Rechazadas}");
    }
}