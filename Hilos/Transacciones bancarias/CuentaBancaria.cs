using System;

class CuentaBancaria
{
    public int Saldo { get; private set; }

    public CuentaBancaria(int saldo)
    {
        Saldo = saldo;
    }

    public void Ingreso(int cant)
    {
        Saldo += cant; //aumentamos el saldo
    }

    public void Reintegro(int cant)
    {
        Saldo -= cant; //reducimos el saldo
    }
}