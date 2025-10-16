using System;
using System.Collections.Generic;
using System.Linq;

internal class Program
{
    private static void Main(string[] args)
    {
        //List<Book> books = new List<Book>();

        //for (int i = 0; i < 3; i++)
        //{
        //    Book b = new Book();

        //    Console.Write($"Enter title of book {i + 1}: ");
        //    b.Title = Console.ReadLine() ?? "";

        //    Console.Write($"Enter author of book {i + 1}: ");
        //    b.Author = Console.ReadLine() ?? "";

        //    Console.Write($"Enter price of book {i + 1}: ");
        //    b.Price = double.Parse(Console.ReadLine() ?? "0");

        //    books.Add(b);
        //}
        //    foreach (var book in books)
        //    Console.WriteLine($"Title: {book.Title}, Author: {book.Author}, Price: {book.Price}");

        //    double avg = books.Average(x => x.Price);
        //    Console.WriteLine($"\nAverage Price: {avg:f2}");
        //--------------------------------------------------

        MembershipType member1 = MembershipType.Regular;
        MembershipType member2 = MembershipType.Premium;
        MembershipType member3 = MembershipType.VIP;

        Console.WriteLine("Membership Types:");
        Console.WriteLine(member1);
        Console.WriteLine(member2);
        Console.WriteLine(member3);
        //Console.ReadLine();
        //-----------------------------------------------------------
        List<Member> members = new List<Member>
        {
            new Member(1, "Mahi", MembershipType.Regular, new Date(10, 5, 2023)),
            new Member(2, "Malak", MembershipType.Premium, new Date(12, 6, 2024)),
            new Member(3, "Mohra", MembershipType.VIP, new Date(30, 11, 2022))
        };

        Console.WriteLine("\n All Members");
        foreach (var m in members)
            Console.WriteLine(m);

        Console.WriteLine("\n VIP Members ");
        foreach (var m in members)
        {
            if (m.Membership == MembershipType.VIP)
                Console.WriteLine(m.Name);
        }

        Console.ReadLine();
    }
}
