
//using System;

//class Program
//{
//    // Question 1
//    static void PrintWelcomeMessage()
//    {
//        Console.WriteLine("Welcome to the Library!");
//    }

//    // Question 2
//    static void PrintBookTitle(string title)
//    {
//        Console.WriteLine("Book title: " + title);
//    }

//    // Question 3
//    static void AddBonusPages(int pages)
//    {
//        pages += 50;
//    }

//    // Question 4
//    static void ApplyDiscount(double[] prices)
//    {
//        prices[0] -= 5;
//    }

//    // Question 5
//    static void AddBonusPagesByRef(ref int pages)
//    {
//        pages += 50;
//    }

//    // Question 6
//    static void PrintBookInfo(string title, int pages = 300)
//    {
//        Console.WriteLine("Title: " + title);
//        Console.WriteLine("Pages: " + pages);
//    }

//    // Question 7
//    // Using named parameters is done when calling the method.

//    // Question 8
//    static void PrintAllTitles(params string[] titles)
//    {
//        foreach (string title in titles)
//        {
//            Console.WriteLine(title);
//        }
//    }

//    static void Main()
//    {
//        // Question 1
//        PrintWelcomeMessage();

//        // Question 2
//        PrintBookTitle("Clean Code");

//        // Question 3
//        int pages = 400;
//        AddBonusPages(pages);
//        Console.WriteLine(pages);

//        // Question 4
//        double[] prices = { 25.5, 40.0 };
//        ApplyDiscount(prices);
//        Console.WriteLine(prices[0]);

//        // Question 5
//        AddBonusPagesByRef(ref pages);
//        Console.WriteLine(pages);

//        // Question 6
//        PrintBookInfo("Clean Code");
//        PrintBookInfo("Refactoring", 450);

//        // Question 7
//        PrintBookInfo(pages: 500, title: "C# Programming");

//        // Question 8
//        PrintAllTitles("Clean Code", "Refactoring", "The Pragmatic Programmer");
//    }
//}
