namespace Main;

public class Staff : Person
{
    private string _school;
    private double _pay;
    public Staff(string name, string addres, string school, double pay) : base(name, addres)
    {
        _pay = pay;
        _school = school;
    }

    public string GetSchool()
    {
        return _school;
    }
    public void SetSchool(string school)
    {
        _school = school;
    }
    
    public double GetPay()
    {
        return _pay;
    }
    public void SetPay(double pay)
    {
        _pay = pay;
    }
    public override string ToString()
    {
        return $"  Staff\nName: {GetName()}\nAddres: {GetAddres()}\nSchool: {GetSchool()}\nPay: {GetPay()}";
    }


}
