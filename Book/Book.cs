using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Book
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Pages { get; set; }
        public string Genre { get; set; }
        public int YearPublished { get; set; }

        public Book(string title, string author, int pages, string genre, int yearPublished)
        {
            Title = title;
            Author = author;
            Pages = pages;
            Genre = genre;
            YearPublished = yearPublished;
        }

    }
}
