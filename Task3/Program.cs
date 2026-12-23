
using System;

class Program
{
    static void Main()
    {
        // Q01: One-Dimensional Array
        double[] prices = { 25.5, 40.0, 33.75 };

        Console.WriteLine("Q01:");
        Console.WriteLine(prices[1]);


        // Q02: Multidimensional Array
        int[,] shelfCopies =
        {
            { 3, 5 },
            { 1, 4 }
        };

        Console.WriteLine("\nQ02:");
        Console.WriteLine(shelfCopies[1, 0]);


        // Q03: Method Without Parameters
        Console.WriteLine("\nQ03:");
        PrintWelcomeMessage();


        // Q04: Method With String Parameter
        Console.WriteLine("\nQ04:");
        PrintBookTitle("Clean Code");


        // Q05: Passing Value Type
        int pages = 400;

        Console.WriteLine("\nQ05:");
        AddBonusPages(pages);
        Console.WriteLine(pages);


        // Q06: Passing Reference Type
        double[] discountPrices = { 25.5, 40.0 };

        Console.WriteLine("\nQ06:");
        ApplyDiscount(discountPrices);
        Console.WriteLine(discountPrices[0]);


        // Q07: Using ref
        Console.WriteLine("\nQ07:");
        AddBonusPagesByRef(ref pages);
        Console.WriteLine(pages);


        // Q08: Replacing Array Using ref
        Console.WriteLine("\nQ08:");
        ReplaceArray(ref discountPrices);
        Console.WriteLine(discountPrices.Length);


        // Q09: Using out
        Console.WriteLine("\nQ09:");
        double foundPrice;

        if (TryGetPrice("Clean Code", out foundPrice))
        {
            Console.WriteLine(foundPrice);
        }
        else
        {
            Console.WriteLine("Book not found");
        }


        // Q10: Optional Parameters
        Console.WriteLine("\nQ10:");
        PrintBookInfo("Clean Code");
        PrintBookInfo("Refactoring", 450);


        // Q11: Named Arguments
        Console.WriteLine("\nQ11:");
        PrintBookInfo(pages: 500, title: "The Pragmatic Programmer");


        // Q12: Params
        Console.WriteLine("\nQ12:");
        PrintAllTitles("Clean Code", "Refactoring", "The Pragmatic Programmer");
    }


    // Q03
    static void PrintWelcomeMessage()
    {
        Console.WriteLine("Welcome to the Library!");
    }


    // Q04
    static void PrintBookTitle(string title)
    {
        Console.WriteLine("Book title: " + title);
    }


    // Q05
    static void AddBonusPages(int pages)
    {
        pages = pages + 50;
    }


    // Q06
    static void ApplyDiscount(double[] prices)
    {
        prices[0] = prices[0] - 5;
    }


    // Q07
    static void AddBonusPagesByRef(ref int pages)
    {
        pages = pages + 50;
    }


    // Q08
    static void ReplaceArray(ref double[] prices)
    {
        prices = new double[] { 10.0, 12.5, 15.0 };
    }


    // Q09
    static bool TryGetPrice(string title, out double price)
    {
        if (title == "Clean Code")
        {
            price = 25.5;
            return true;
        }
        else
        {
            price = 0;
            return false;
        }
    }


    // Q10
    static void PrintBookInfo(string title, int pages = 300)
    {
        Console.WriteLine("Title: " + title);
        Console.WriteLine("Pages: " + pages);
    }


    // Q12
    static void PrintAllTitles(params string[] titles)
    {
        foreach (string title in titles)
        {
            Console.WriteLine(title);
        }
    }
}
