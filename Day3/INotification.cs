namespace CSharp_Day3;

// we want to build a system to send (Email, SMS) notifications 

public interface INotification
{
    void Send(string message);
}

public class EmailNot : INotification
{
    public void Send (string message)
    {
        Console.WriteLine("Email : " + message);
    }
}

public class SmsNot : INotification
{
    public void Send (string message)
    {
        Console.WriteLine ("SMS : " + message);        

    }
}
