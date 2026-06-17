public class Book
{
    public int Id {get;set;}
    public string Title {get;set;}
    public uint ISBN {get;set;}
    public int AuthorId {get;set;}
    public int PublishedYear {get;set;}
    public bool IsAvailable {get;set;}

    public Author Author {get;set;}

    public int CategoryId {get;set;}
    public Category Category {get;set;}

}