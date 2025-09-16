using System;

class Pato : Animal, Ivolar
{
    public override void Comer()
    {
        Console.WriteLine("El pato come semillas");
    }

    public void Volar()
    {
        Console.WriteLine("El pato Vuela");
    }
}