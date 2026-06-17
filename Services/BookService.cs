using System.Runtime.Serialization;
using Microsoft.EntityFrameworkCore;

public class BookService : IBookService
{
    private readonly IBookRepository _repo;

    public BookService(IBookRepository repo)
    {
        _repo = repo;
    }
    public async Task<List<Book>> GetAllAsync() => await _repo.GetAllAsync();
    public async Task<List<Book>> GetAvaiableAsync() => await _repo.GetAvaiableAsync();
    public async Task<List<Book>> GetByAuthorAsync(int authorId) => await _repo.GetByAuthorAsync(authorId);
    public async Task<Book?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);

    public async Task AddAsync(Book book) => await _repo.AddAsync(book);
    public async Task UpdateAsync(int id, Book book)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing == null) return;


        existing.AuthorId = book.AuthorId;
        existing.Title = book.Title;
        existing.ISBN = book.ISBN;
        existing.PublishedYear = book.PublishedYear;
        existing.IsAvailable = book.IsAvailable;
        existing.CategoryId = book.CategoryId;

        await _repo.UpdateAsync(existing);
    }
    public async Task DeleteAsync(int id) => await _repo.DeleteAsync(id);
}