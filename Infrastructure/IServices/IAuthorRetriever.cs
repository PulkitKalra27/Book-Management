using Book_Management.Models;

namespace Book_Management.Infrastructure.IServices
{
    public interface IAuthorRetriever
    {
        Task<IEnumerable<Author>> GetAllAuthorsAsync();
        Task<Author?> GetAuthorByIDAsync(int authorID);
        Task EditAuthor(Author editAuthor);
        Task DeleteAuthor(int id);
        Task AddAuthor(Author addingauthor);
    }
}
