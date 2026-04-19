using EFCore_assignment_1.Data;
using EFCore_assignment_1.Models;

namespace EFCore_assignment_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();

            // Creating 3 Authors
            //var a1 = new Author("Ahmed", "Mohamed", "ahmed@example.com", "Short bio 1", new DateTime(1970, 10, 20));
            //var a2 = new Author("Khaled", "Ali", "khaled@example.com", "Short bio 2", new DateTime(1980, 2, 13));
            //var a3 = new Author("Mona", "Hassan", "mona@example.com", "Short bio 3", new DateTime(1990, 12, 31));

            //// Creating 3 Categories
            //var c1 = new Category("Fiction", "Fictional books", true);
            //var c2 = new Category("Non-Fiction", "Non-Fictional books", true);
            //var c3 = new Category("Science", "Scientific books", true);

            //// Creating 3 Books
            //var b1 = new Book("Book 1", "B-1010", 100, 60, 2010, true, a1, c1);
            //var b2 = new Book("Book 2", "B-1020", 150, 80, 2015, true, a2, c2);
            //var b3 = new Book("Book 3", "B-1030", 200, 100, 2020, true, a3, c3);

            //context.Categories.AddRange(c1, c2, c3);
            //context.Authors.AddRange(a1, a2, a3);
            //context.Books.AddRange(b1, b2, b3);

            //context.SaveChanges();

            var books = context.Books.Select(b => new { b.Id, b.ISBN, b.Author.FirstName, b.Author.LastName }).ToList();
            foreach (var book in books)
                Console.WriteLine($"Id: {book.Id}, ISBN: {book.ISBN}, Author: {book.FirstName} {book.LastName}");



        }
    }
}
