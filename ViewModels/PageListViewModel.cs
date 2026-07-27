using System.Linq;
namespace Book_Management.ViewModels
{
    public class PageList<T>
    {
        public List<T> items { get; set; } = new List<T>();
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
        public int PageSize { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;

        public PageList(List<T> items, int count, int pageNum,  int pageSize, decimal? Minprice, decimal? Maxprice)
        {
            TotalCount = count;
            CurrentPage = pageNum;
            PageSize = pageSize;
            MinPrice = Minprice; 
            MaxPrice = Maxprice;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            this.items.AddRange(items);
        }
        public static PageList<T> Create(IEnumerable<T> items, int totalcount, int pageNumber, int pageSize, decimal? MinPrice , decimal? MaxPrice)
        {
            return new PageList<T>(items.ToList(), totalcount, pageNumber, pageSize, MinPrice, MaxPrice);
        }
        public static PageList<T> Created(IQueryable<T> source, int pageNumber, int pageSize,decimal? MinPrice, decimal? MaxPrice)
        {
            var count = source.Count();
            var items = source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
            return new PageList<T>(items, count, pageNumber, pageSize, MinPrice,MaxPrice);
        }
    }
}
