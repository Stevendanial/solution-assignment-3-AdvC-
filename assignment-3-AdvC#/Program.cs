using static System.Reflection.Metadata.BlobBuilder;

namespace assignment_3_AdvC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>
        {
            new Book("111", "C# Basics", new string[]{"John Doe"}, new DateTime(2020, 5, 1), 150),
            new Book("222", "ASP.Net Core", new string[]{"Jane Smith", "Mark Lee"}, new DateTime(2021, 8, 10), 200),
            new Book("333", "Advanced C#", new string[]{"Tom Jerry"}, new DateTime(2022, 3, 15), 250)
        };



            #region A-delegate

            BookDelegate fPtr1 = BookFunctions.GetTitle;
            foreach (var book in books)
                Console.WriteLine(fPtr1(book));

            #endregion


            #region B-BCL Delegate

            LibraryEngine.ProcessBooks(books, BookFunctions.GetAuthor);

            #endregion



            #region c-Anonymous Method
            LibraryEngine.ProcessBooks(books, delegate (Book b) { return b.ISBN; });


            #endregion


            #region d-Lambda Expression

            LibraryEngine.ProcessBooks(books, b =>  b.PublicationDate.ToShortDateString());

            #endregion



        }
    }
}
