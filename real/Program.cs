class Book
{
    string Title;
    String Author;
    String ISBN;

    public Book(string bookTitle, string bookAuthor, string bookISBN)
    {
        Title = bookTitle;
        Author = bookAuthor;
        ISBN = bookISBN;
    }
    void DisplayInfo()
    {
        Console.WriteLine($"Book title: {Title}");
        Console.WriteLine($"Book author: {Author}");
        Console.WriteLine($"Book ISBN: {ISBN}");
    }
    static void Main(string[] args)
    {
        // Create a new instance of the book class
        // note how the object name differs from the class name
        Book book = new Book("C# for beginners", "Bill gates", "1234567";

        // output book information to the console
        book.DisplayInfo();
       
    }
}