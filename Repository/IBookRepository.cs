public interface IBookRepository
{
    Task<List<Book>> GetAllAsync();
    Task<List<Book>> GetAvaiableAsync();
    Task<List<Book>> GetByAuthorAsync(int authorId);
    Task<Book?> GetByIdAsync(int id);

    Task AddAsync(Book book);
    Task UpdateAsync(Book book);
    Task DeleteAsync(int id);
}