using System;

class Banco
{
    public CuentaBancaria[] Cuentas = new CuentaBancaria[5];

    public int Aplicadas;
    public int Rechazadas;

    private readonly object cerrojo = new object();

    public Banco()
    {
        for (int i = 0; i < Cuentas.Length; i++)
        {
            Cuentas[i] = new CuentaBancaria(1000); //saldo inicial de cada cuenta
        }
    }

    public void Transferir(Transaccion t)
    {
        lock (cerrojo) //protegemos toda la transferencia
        {
            if (Cuentas[t.Origen].Saldo >= t.Cantidad) //comprobamos si hay saldo suficiente
            {
                Cuentas[t.Origen].Reintegro(t.Cantidad);
                Cuentas[t.Destino].Ingreso(t.Cantidad);
                Aplicadas++;
            }
            else
            {
                Rechazadas++; //contamos las transferencias rechazadas
            }
        }
    }
}