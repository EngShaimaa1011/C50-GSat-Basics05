namespace Task_04
{

    #region Question 1 - Private
    class Book
    {
        private string password = "secret";
        
        #region Question 2 - Internal

        internal int copiesInStock = 5;

        #endregion

        #region Question 3 - Public

        public string Title;

        #endregion

        #region Question 4 - Genre Property

        public Genre Genre { get; set; }

        #endregion

    }

    #endregion
    #region Question 4 - Enum Declaration

    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }

    #endregion
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question 1 - Print Private
            //Q-1 Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why?

                        Book book = new Book();

            //Console.WriteLine(book.password);
            // errorr because the password field is private and can't be accessed from outside the book class .Also  private field can only be accessed inside its own class.

            #endregion


            #region Question 2 - Print Internal
            //Q-2 Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile? Why?
            Console.WriteLine(book.copiesInStock);
            //Yes, it will compile because internal members are accessible within the same assembly.

            #endregion

            #region Question 3 - Set and Print Title
            //Q-3 Add a public string Title; field to Book. Set it and print it from Main
            book.Title = "Clean Code";

            Console.WriteLine(book.Title);

            #endregion

            #region Question 4 - Assign Genre
            //Q-4 Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book, assign it Genre.Science, and print it
            
            book.Genre = Genre.Science;

            Console.WriteLine(book.Genre);

            #endregion


            #region Question 5 - Enum to Int
            //Q-5 Using the Genre enum above, print the underlying int value of  Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int
          
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);

            #endregion

            #region Question 6 - Int to Enum
            //Q-6 Given int genreNumber = 1;, cast it into a Genre value and print the result.
            int genreNumber = 1;

            Genre selectedGenre = (Genre)genreNumber;

            Console.WriteLine(selectedGenre);

            #endregion

            #region Question 7 - Enum to String
            // Q-7 Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it
            Genre genre = Genre.Fiction;

            string genreString = genre.ToString();

            Console.WriteLine(genreString);

            #endregion

            #region Question 8 - String to Enum
            //Q-8 Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and print the result.
            string genreText = "Science";

            Genre parsedGenre = Enum.Parse<Genre>(genreText);

            Console.WriteLine(parsedGenre);

            #endregion

            #region Question 9 - Enum TryParse
            //Q-9 Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to attempt the conversion.Print "Unknown genre" if it fails.
            string genreText2 = "Mystery";

            bool isValid = Enum.TryParse<Genre>(
                genreText2,
                out Genre result
            );

            if (isValid)
            {
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }

            #endregion
        }
    }
}
