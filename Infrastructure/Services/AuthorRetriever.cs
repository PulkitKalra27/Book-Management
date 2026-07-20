using Book_Management.Context;
using Book_Management.Infrastructure.IServices;
using Book_Management.Models;
using Microsoft.EntityFrameworkCore;
namespace Book_Management.Infrastructure.Services
{
    public class AuthorRetriever : IAuthorRetriever
    {
        private readonly BookDBContext _context;

        public AuthorRetriever(BookDBContext context)
        {
            _context = context;
        }

        public async Task EditAuthor(Author editAuthor)
        {
            var existauth = await GetAuthorByIDAsync(editAuthor.ID);
            if (existauth != null)
            {
                existauth.ID = editAuthor.ID;
                existauth.AuthorName = editAuthor.AuthorName;
                existauth.AuthorNo = editAuthor.AuthorNo;
                existauth.AuthorContry = editAuthor.AuthorContry;
                existauth.AuthorExist = true;
            }
            await _context.SaveChangesAsync();

        }
        public async Task DeleteAuthor(int id)
        {
            var delauthor = await GetAuthorByIDAsync(id);

            if (delauthor != null)
            {
                delauthor.AuthorExist = false;
            }
            await _context.SaveChangesAsync();
        }
        public async Task AddAuthor(Author addingauthor)
        {
            addingauthor.AuthorExist = true;
            await _context.Author.AddAsync(addingauthor);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Author>> GetAllAuthorsAsync()
        {
            return await _context.Author.Include(b=>b.books).ToListAsync();
        }
        public async Task<Author?> GetAuthorByIDAsync(int authorID)
        {
            return await _context.Author.Include(b => b.books).FirstOrDefaultAsync(a => a.ID == authorID);
        }
    }
}
