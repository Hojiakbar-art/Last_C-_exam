public interface Ilibrary
{
    public void AddBook(Book book);
    public void DisplayBook();
    public void UpdateBook();
    public void DeleteBook(Book book);
    public string SearchByTitle();
    public string SearchByAuthor();
}