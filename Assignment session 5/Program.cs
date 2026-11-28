namespace Assignment_session_5
{
    #region Q1
    /* Add a private string password = "secret"; field to a Book class. Try to print it from Main
    (outside the class). What happens, and why? */


    //internal class Book
    //{
    //    private string password = "secret";
    //}

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Console.WriteLine(Book.password);
    //    }
    //}
    #endregion
    /* it won't be printed because the protection level of password "private" , so it's only accessible in its scope.*/

    #region Q2
    /* Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile?
     Why?*/
    //internal class Book
    //{
    //    internal int copiesInStock = 5;
    //}

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Book book = new Book();
    //        Console.WriteLine(book.copiesInStock);
    //    }
    //}

    /* Yes it compiles because it's internal ( accesible through its scope & it's project ) */
    #endregion

    #region Q3
    /* Add a public string Title; field to Book. Set it and print it from Main.*/

    //internal class Book
    //{
    //    public string Title = "The Bell Jar";
    //}

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Book book = new Book();
    //        Console.WriteLine(book.Title);
    //    }
    //}
    #endregion

    #region Q4
    /* Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
    assign it Genre.Science, and print it.*/

    //enum Genre { Fiction, NonFiction, Science };

    //internal class Book
    //{
    //    public Genre GenreName;
    //}

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Book book = new Book();
    //        book.GenreName = Genre.Science;
    //        Console.WriteLine(book.GenreName);
    //    }
    //}
    #endregion

    #region Q5
    /* Using the Genre enum above, print the underlying int value of
    Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.*/

    //enum Genre { Fiction, NonFiction, Science };

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Console.WriteLine((int)Genre.Fiction);
    //        Console.WriteLine((int)Genre.NonFiction);
    //        Console.WriteLine((int)Genre.Science);
    //    }
    //}
    #endregion

    #region Q6
    /*Given int genreNumber = 1;, cast it into a Genre value and print the result.*/

    //enum Genre { Fiction, NonFiction, Science };

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        int genreNumber = 1;

    //        Genre GenreName = (Genre)genreNumber;
    //        Console.WriteLine(GenreName);
    //    }
    //}
    #endregion

    #region Q7
    /*Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.
    */

    //enum Genre { Fiction, NonFiction, Science };
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Genre genre = Genre.Fiction;
    //        Console.WriteLine(genre.ToString());
    //    }
    //}
    #endregion

}