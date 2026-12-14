using System;
using System.Threading;

class Calculo
{

    public void Calcular(int inicio)
    {
        for (int i = inicio; i <= 1000; i++)
        {
            if (i % 2 == inicio)
            {
                Console.WriteLine($"Thread {Thread.CurrentThread.Name}: {i}");
                //Thread.Sleep(100);
            }
        }
    }
}


    class Ej2
    {
        static void Main()
        {
            Calculo a = new Calculo();
            Calculo b = new Calculo();

            Thread hiloPares = new Thread(() => a.Calcular(0));
            Thread hiloImpares = new Thread(() => b.Calcular(1));

            hiloPares.Name = "Pares";
            hiloImpares.Name = "Impares";

            hiloPares.Start();
            hiloImpares.Start();

            hiloPares.Join();
            hiloImpares.Join();

            Console.WriteLine("Fin");
        }
    }
