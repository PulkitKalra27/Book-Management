using System.Data;
using AutoMapper;
using Book_Management.Context;
using Book_Management.Infrastructure.IServices;
using Book_Management.Models;
using Book_Management.ViewModel;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
namespace Book_Management.Infrastructure.Services
{
    public class BookRetriever : IBookRetriever
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        //private readonly BookDBContext _context;
        public BookRetriever(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("SQLServerConnection");
        }
        
        public async Task<(IEnumerable<BookProduct> Books, int TotalCount, decimal? MinPrice, decimal? MaxPrice)> GetPageAsync(int pageNumber, int pageSize, decimal? MinPrice, decimal? MaxPrice)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@pageNumber", pageNumber < 1 ? 1 : pageNumber);
                parameters.Add("@pageSize", pageSize);
                parameters.Add("@TotalCount", dbType:DbType.Int32, direction:ParameterDirection.Output);
                parameters.Add("@MinPrice", MinPrice);
                parameters.Add("@MaxPrice", MaxPrice);

                var books = await db.QueryAsync<BookProduct, Author, BookProduct>("spBook_GetPage",
                    (book,author) => { book.Author = author; return book; },
                    parameters,
                    splitOn:"ID",
                    commandType:CommandType.StoredProcedure
                );
                int totalcount = parameters.Get<int>("@TotalCount");
                
                return(books, totalcount, MinPrice, MaxPrice);
            }
        }
        public async Task EditBook(BookProduct editBook)// model-
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                await db.ExecuteAsync("spBook_EditAdd", new
                {
                    BookID = editBook.BookID,
                    editBook.BookTitle,
                    editBook.ISBN,
                    editBook.Genre,
                    editBook.Price,
                    AuthorID = editBook.AuthorID
                }, commandType: CommandType.StoredProcedure);

            }
            //var existbook = await GetBookByIDAsync(editBook.BookID);

                //if ( existbook != null)
                //{
                //    existbook.BookTitle = editBook.BookTitle;
                //    existbook.ISBN = editBook.ISBN;
                //    existbook.Genre = editBook.Genre;
                //    existbook.Price = editBook.Price;
                //    existbook.UpdatedDate = DateTime.Now;
                //}
                //await _context.SaveChangesAsync();
        }
        public async Task Delete(int id)
        {
            using(IDbConnection db = new SqlConnection(_connectionString))
            {
                await db.ExecuteAsync("spBook_Delete",
                    new { BookID = id }, commandType: CommandType.StoredProcedure);
            }
            //var deletebook = await GetBookByIDAsync(id);
            //if (deletebook != null)
            //{
            //    deletebook.IsDeleted = true;
            //    deletebook.IsAvailable = false;
            //}
            //await _context.SaveChangesAsync();
        }
        public async Task Add(BookProduct addingbook)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                await db.ExecuteAsync("spBook_EditAdd", new

                {
                    BookID=0,
                    addingbook.BookTitle,
                    addingbook.ISBN,
                    addingbook.Genre,
                    addingbook.Price,
                    AuthorID = addingbook.AuthorID
                }, commandType: CommandType.StoredProcedure);
                

            }
            //    //addingbook.BookID = await _context.BookProduct.AnyAsync()? BookProduct.MaxAsync(i => i.BookID) + 1 : 1;
            //    addingbook.CreatedDate = DateTime.Now;
            //    addingbook.IsAvailable = true;
            //    await _context.BookProduct.AddAsync(addingbook);
            //    await _context.SaveChangesAsync();

        }
        public async Task Publish(int id)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                await db.ExecuteAsync("spBook_Publish", 
                    new{BookID = id }, commandType: CommandType.StoredProcedure);
            }
            //var pubbook = await GetBookByIDAsync(id);
            //if(pubbook != null)
            //{
            //    pubbook.PublishedDate = DateTime.Now;
            //}
            //await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<BookProduct>> GetAllBooksAsync(int bookID = 0)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                var books = await db.QueryAsync<BookProduct, Author, BookProduct>
                    ("spBook_Get", (book, author) =>
                    {
                        book.Author = author;
                        return book;
                    }, new { BookID = bookID }, splitOn: "ID", commandType: CommandType.StoredProcedure);
                return books;   
            }
            //return await _context.BookProduct.Include(b => b.Author).ToListAsync();
        }
        public async Task<BookProduct?> GetBookByIDAsync(int bookID)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                var bookresult = await db.QueryAsync<BookProduct, Author, BookProduct>
                    ("spBook_Get", (book, author) =>
                    {
                        book.Author = author;
                        return book;
                    }, new { BookID = bookID }, splitOn: "ID", commandType: CommandType.StoredProcedure);
                return bookresult.FirstOrDefault();
            }
            //return _context.BookProduct.Include(b => b.Author)  .FirstOrDefault(b => b.BookID == bookID);

        }
    }
}
