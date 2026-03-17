using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Book
{
    internal static class Program
    {

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }


        public partial class Form1 : Form
        {
            List<Book> books = new List<Book>();


            private void btnLoadBooks_Click(object sender, EventArgs e)
            {
                books = new List<Book>()
            {
                new Book("The Hobbit", "J.R.R. Tolkien", 310, "Fantasy", 1937),
                new Book("1984", "George Orwell", 328, "Dystopian", 1949),
                new Book("To Kill a Mockingbird", "Harper Lee", 281, "Classic", 1960),
                new Book("Pride and Prejudice", "Jane Austen", 279, "Romance", 1813),
                new Book("The Da Vinci Code", "Dan Brown", 489, "Thriller", 2003)
            };

            }
        }
    }
}
