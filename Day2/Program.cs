using System;

class Car
{
    string type = "BMW";
}

class Major
{
    public string Name = "";
}

class Program
{
    static void Main(string[] args)
    {
        // Task 1

        int age = 23;
        double cash = 10.5;
        bool smart = true;

        int[] nums = { 1, 2, 3 };
        string name = "abd";
        Car myCar = new Car();

        Console.WriteLine(age.GetType());
        Console.WriteLine(cash.GetType());
        Console.WriteLine(smart.GetType());

        Console.WriteLine(nums.GetType());
        Console.WriteLine(name.GetType());
        Console.WriteLine(myCar.GetType());


        // Task 2

        DemonstrateCopyBehavior();

        #nullable enable

Console.Write("Enter your name: ");
string? namee = Console.ReadLine();

if (namee is not null)
{
    Console.WriteLine("Hello, "+ namee);
}
else
{
    Console.WriteLine("No name was entered.");
}
    }

    static void DemonstrateCopyBehavior()
    {
        

        int majorNumber1 = 1;
        int majorNumber2 = majorNumber1;

        Console.WriteLine("Value Type:");

        Console.WriteLine(
            "Before: majorNumber1 = " + majorNumber1 + "| majorNumber2 = " + majorNumber2
        );

        majorNumber2 = 2;

        Console.WriteLine(
            "After: majorNumber1 = " + majorNumber1 + "| majorNumber2 = " + majorNumber2
        );


        Major major1 = new Major();
        major1.Name = "Computer Engineering";

        Major major2 = major1;

        Console.WriteLine("Reference Type:");

        Console.WriteLine(
            "Before: major1 = " + major1.Name +"| major2 = " + major2.Name
        );

        major2.Name = "Computer Science";

        Console.WriteLine(
            "After: major1 = " + major1.Name + "| major2 = " + major2.Name
        );
        
        
        // task 3 
        int score = 85;

        string grade = GetGrade(score);

        Console.WriteLine("Grade = "+ grade);

    }
    static string GetGrade(int score)
    {
        return score switch
        {
            >= 90 => "A",
            >= 80 => "B",
            >= 70 => "C",
            >= 60 => "D",
            _ => "F"
        };
    }

    

    
}
