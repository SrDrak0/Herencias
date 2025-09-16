using System;
class Program
{
    static void Main(string[] args)
    {
        Pato Willy = new Pato();
        Ballena Lucas = new Ballena();
        Jet Billy = new Jet();
        Willy.Comer();
        Willy.Volar();
        Lucas.Comer();
        Billy.Volar();
        List<string> nombres = new List<string>();
        nombres.Add("Juan");
        nombres.Add("Angelo");
        nombres.Add("Dania");
        nombres.Add("Pedro");
        foreach (string nombre in nombres)
        {
            Console.WriteLine(nombre);
        }
    }
}