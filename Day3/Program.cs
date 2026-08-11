namespace CSharp_Day3;
{
    
    internal class Program
    {
        public static void SendNot (INotification notification)
    {
        notification.Send ("Your Book Is Ready");
    }
        static void Main(string[] args)
        {
           SendNot(new EmailNot ());
           SendNot(new SmsNot ());

        }
    }
}