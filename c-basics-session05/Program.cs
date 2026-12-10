namespace c_basics_session05
{
    public enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }

    public class Book
    {
        private string password = "secret";
        internal int copiesInStock = 5;
        public string Title;
        public Genre Genre { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Book myBook = new Book();

            // Q1: Compile-time error because 'password' is private and inaccessible outside the Book class.

            // Q2: Yes, it compiles and prints 5 because 'internal' allows access within the same assembly.
            Console.WriteLine(myBook.copiesInStock);

            myBook.Title = "Clean Code";
            Console.WriteLine(myBook.Title);

            myBook.Genre = Genre.Science;
            Console.WriteLine(myBook.Genre);

            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);

            int genreNumber = 1;
            Genre castedGenre = (Genre)genreNumber;
            Console.WriteLine(castedGenre);

            Genre genre = Genre.Fiction;
            string genreString = genre.ToString();
            Console.WriteLine(genreString);

            string genreText = "Science";
            Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(parsedGenre);

            string invalidGenreText = "Mystery";
            if (Enum.TryParse(invalidGenreText, out Genre result))
            {
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
        }
    }
}