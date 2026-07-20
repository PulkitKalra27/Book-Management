using System.Linq;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
namespace Book_Management.ViewModels
{
    public class PageList<T>
    {
        public List<T> items { get; set; } = new List<T>();
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
        public int PageSize { get; set; }
        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;

        public PageList(List<T> items, int count, int pageNum,  int pageSize)
        {
            TotalCount = count;
            CurrentPage = pageNum;
            PageSize = pageSize;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            this.items.AddRange(items);
        }
        public static PageList<T> Create(IQueryable<T> source, int pageNumber, int pageSize)
        {
            var count = source.Count();
            var items = source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
            return new PageList<T>(items, count, pageNumber, pageSize);
        }
    }
}
