namespace Main;

public class Dog : Animal
{
    public Dog(string name) : base(name)
    {
    }

    public override void Greets()
    {
        System.Console.WriteLine("Woooof");
    }
    public void Greets(Dog anather)
    {
        System.Console.WriteLine("Woooooooooooof");
    }

}
