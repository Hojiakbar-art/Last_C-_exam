public class Library : Ilibrary
{
    public List<Book> Books{get;set;} = []; 
    public void AddBook(Book book)
    {
        Books.Add(book);
    }
    public void DisplayBook()
    {
        foreach (var item in Books)
        {
            System.Console.WriteLine(item);
        }
    }
    public void UpdateBook()
    {
        foreach (var item in Books)
        {
            System.Console.WriteLine(item);
        }
    }
    public void Deletebook(Book book)
    {
        Books.Remove(book);
    }
    public Book SearchByTitle()
    {
        var book = new Book();
        foreach (var item in Books)
        {
            if (item.Title == book.Title)
            {
                item.Title=book.Title;
                break;
            }
        }
        return book;
    }
    public Book SearchByAuthor()
    {
        var book = new Book();
        foreach (var item in Books)
        {
            if (item.Author == book.Author)
            {
                item.Author=book.Author;
                break;
            }
        }
        return book;
    }
    
}