using Book_Management.Models;

namespace Book_Management.Infrastructure.IServices
{
    public interface IBookRetriever
    {
        Task<IEnumerable<BookProduct>> GetAllBooksAsync(int bookID = 0);
        Task<BookProduct?> GetBookByIDAsync(int bookID);
        Task EditBook(BookProduct editBook);
        Task Delete(int id);
        Task Add(BookProduct addingbook);
        Task Publish(int id);
        Task<(IEnumerable<BookProduct> Books, int TotalCount, decimal? MinPrice, decimal? MaxPrice)> GetPageAsync(int pageNumber, int pageSize, decimal? MinPrice,decimal? MaxPrice);
    }
}
