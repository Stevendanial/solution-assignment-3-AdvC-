using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_3_AdvC_
{
    public  class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string[] Author { get; set; }

        public DateTime PublicationDate { get; set; }
        
        public decimal Price { get; set; }

        public Book( string _ISBN , string _Title , string[] _Authors , DateTime _publicationDate, decimal _price)
        {
            ISBN = _ISBN;
            Title = _Title;
            Author = _Authors;
            PublicationDate = _publicationDate;
            Price = _price;

        }

        public override string ToString()
        {
            string authors = string.Join(", ", Author); // due to all name of author 
            return $"{Title} - {authors} - {Price} - {ISBN} - {PublicationDate.ToShortDateString()}";
        }


    }
}
