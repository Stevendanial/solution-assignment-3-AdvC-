using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_3_AdvC_
{
    internal static class LibraryEngine
    {

        public static void ProcessBooks(List<Book> books, Func<Book, string> fPtr)
        {
            foreach (Book b in books)
            {
                Console.WriteLine(fPtr(b));
            }
        }
    }
}
