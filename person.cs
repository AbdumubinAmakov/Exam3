namespace Exam3;

public class person
{
    private string _name;
    private string _addres;

    public   person (string name, string addres)
    {
        _name=name;
        _addres=addres;
    }
    
    public string Getname()
    {
        return _name;
    }

    public string GetAddres()
    {
        return _addres;
    }

    public void SetAddres (string addres)
    {
        
    }

    public override string ToString()
    {
        return $"Person: name = {_name}, addres = {_addres}";
    }

}
