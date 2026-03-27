namespace Main;

public class Person
{
    private string _name;

    private string _addres;
    
    public Person(string name, string addres)
    {
        _name = name;
        _addres = addres;
    }
    public string GetName()
    {
        return _name;
    }
    public void SetAddres(string addres)
    {
        _addres = addres;
    }
    public string GetAddres()
    {
        return _addres;
    }

    public override string ToString()
    {
        return $"{_name}\n{_addres}";
    }

}
