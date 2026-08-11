namespace CSharp_Day3;

public class Member
{
    private string name;

    public string Name
    {
        get => name;

        set
        {
            if(string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Name cannot be empty");

            name = value;
        }
    }
        public Member (string nname)
    {
        if(string.IsNullOrWhiteSpace(nname))
        throw new ArgumentException("Name cannot be empty");
        name = nname;
    }
    
}