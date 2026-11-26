using System;

namespace BookAssignment
{
    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }

    class Book
    {
        private string password = "secret";
        internal int copiesInStock = 5;
        public string Title;
        public Genre Genre { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();

            // Q1: private field
            // Console.WriteLine(book.password);
            // this gives a compile error (CS0122: 'Book.password' is inaccessible due to its protection level)
            // because private means the field can only be used inside the Book class itself,
            // and Main is in a different class (Program)

            // Q2: internal field
            Console.WriteLine("Copies in stock: " + book.copiesInStock);
            // it compiles and prints 5, because internal means accessible anywhere inside the same project (assembly)
            // and Book and Program are both in the same project

            // Q3: public field
            book.Title = "Clean Code";
            Console.WriteLine("Title: " + book.Title);

            // Q4: enum property
            book.Genre = Genre.Science;
            Console.WriteLine("Genre: " + book.Genre);

            // Q5: enum underlying int values
            Console.WriteLine("Fiction = " + (int)Genre.Fiction);
            Console.WriteLine("NonFiction = " + (int)Genre.NonFiction);
            Console.WriteLine("Science = " + (int)Genre.Science);

            // Q6: int to enum
            int genreNumber = 1;
            Genre genreFromNumber = (Genre)genreNumber;
            Console.WriteLine("Genre from number 1: " + genreFromNumber);

            // Q7: enum to string
            Genre genre = Genre.Fiction;
            string genreString = genre.ToString();
            Console.WriteLine("Genre as string: " + genreString);

            // Q8: string to enum using Enum.Parse
            string genreText = "Science";
            Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine("Parsed genre: " + parsedGenre);

            // Q9: Enum.TryParse with invalid value
            string wrongText = "Mystery";
            Genre result;
            if (Enum.TryParse(wrongText, out result))
            {
                Console.WriteLine("Parsed genre: " + result);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }

            Console.ReadKey();
        }
    }
}
