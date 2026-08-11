namespace CSharp_Day3;

public class Loan
{
    public Book Book {get;}
    public Member Member {get;}

    public Loan(Book book , Member member)
    {
        Book = book ?? throw new ArgumentException(nameof(book));
        Member = member ?? throw new ArgumentException(nameof(member));
        
    }

        public void DisplayLoan()
    {
        Console.WriteLine(Member.Name + "Borrowed : " + Book.Title + "By :" + Book.Auther);
    }
}