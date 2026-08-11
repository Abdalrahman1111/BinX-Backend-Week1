using CSharp_Day3;



    class Program
    {
        static async Task<string> GetLibraryStatusAsync()
{
    await Task.Delay(2000);

    return "Library data loaded successfully.";
}
        static async Task Main(string[] args)
     {

            Book book1 = new Book("Clean Code", "Robert Martin");
            Book book2 = new Book("C# in Depth", "Jon Skeet");
            Book book3 = new Book("Design Patterns", "Erich Gamma");
            Book book4 = new Book("The Pragmatic Programmer", "David Thomas");

            Member member1 = new Member("Ahmad");
            Member member2 = new Member("Omar");
            Member member3 = new Member("Sara");
            Member member4 = new Member("Khaled");

            List <Loan> loans = new List<Loan>()
            {
                new Loan (book1,member1),
                new Loan (book2,member2),
                new Loan (book3,member3),
                new Loan (book4,member4),
                new Loan (book1,member4),
                new Loan (book1,member2),
                new Loan (book3,member1),
                new Loan (book2,member3)
            };

            // Filter (The books wich Ahmad Take it)
                    var ahmadLoans = loans.Where(item => item.Member.Name == "Ahmad");
                    foreach (var lo in ahmadLoans)
                {
                        lo.DisplayLoan(); // Results
                }
                 Console.WriteLine("_____");
            // Projection (Select The authers only)

            var auth = loans.Select(loan => loan.Book.Auther);
            foreach (var au in auth)
        {
                Console.WriteLine(au);
        }       Console.WriteLine("_____");
            // aggrecation (The count of the loans)

            int totalloans = loans.Count();
            Console.WriteLine($"Total Loans : {totalloans}");
               
            Console.WriteLine("_____");

            string result = await GetLibraryStatusAsync();

            Console.WriteLine(result);

            Console.WriteLine("_____");
            Console.WriteLine("Enter your age please : ");
            try
        {
            
        
            string input = Console.ReadLine();
            int age = int.Parse(input);
            Console.WriteLine($"Your age is : {age}");

        }
        catch(FormatException)
        {
            Console.WriteLine("Invalid input, Please enter a valid number :)");
        }
        

    }
    
    }

