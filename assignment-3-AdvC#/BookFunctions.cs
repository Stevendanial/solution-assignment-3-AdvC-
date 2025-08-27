using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_3_AdvC_
{
    public delegate string BookDelegate(Book b);

    public static class BookFunctions
    {
        public static string GetISBN(Book book)
        {
            return book.ISBN;
        }

        public static string GetPublicationDate(Book book)
        {
            return book.PublicationDate.ToShortDateString();
        }


        public static string GetTitle(Book book)
        {
            return book.Title;
        }

        public static string GetAuthor(Book book)
        {
            return string.Join(", ", book.Author);
        }


    }
}
