namespace Main;

class BigDog : Dog
{
    public BigDog(string name) : base(name) {}

    public override void Greets()
    {
        Console.WriteLine("Wooow");
    }

    public void Greets(Dog anather)
    {
        Console.WriteLine("Wooooooow");
    }

    public void Greets(BigDog another)
    {
        Console.WriteLine("Woooooooooooow");
    }
}