using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_assignment_1.Models
{
    internal class Book
    {
        public Book() { }
        public Book(string title, string iSBN, decimal price, int numberOfPages, int publicationYear, bool isInStock, Author author, Category bookCategory)
        {
            Title = title;
            ISBN = iSBN;
            Price = price;
            NumberOfPages = numberOfPages;
            PublicationYear = publicationYear;
            IsInStock = isInStock;
            Author = author;
            BookCategory = bookCategory;
        }

        public int Id { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public decimal Price { get; set; }
        public int NumberOfPages { get; set; }
        public int PublicationYear { get; set; }
        public bool IsInStock { get; set; }
        public Author Author { get; set; }
        public Category BookCategory { get; set; }

    }
}
