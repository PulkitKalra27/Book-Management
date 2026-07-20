using AutoMapper;
using Book_Management.Context;
using Book_Management.Infrastructure.IServices;
using Book_Management.Infrastructure.Services;
using Book_Management.Models;
using Book_Management.ViewModel;
using Book_Management.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
namespace Book_Management.Controllers
{
    public class BookProductController : Controller
    {
        private readonly IAuthorRetriever _authorRetriever;
        private readonly IBookRetriever _bookRetriever;
        private readonly IMapper _mapper;
        public BookProductController(IBookRetriever bookRetriever, IAuthorRetriever authorRetriever, IMapper mapper)
        {
            _authorRetriever = authorRetriever;
            _bookRetriever = bookRetriever;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> Index(string Sorting = "default",int pageNumber = 1, int pageSize = 5)
        {
            if (pageNumber < 1) pageNumber = 1;
            var books = await _bookRetriever.GetAllBooksAsync();
            var bookdata = books.Where(b => b.IsDeleted == false).AsQueryable();
            switch(Sorting)
            {
                case "title_asc":
                    bookdata = bookdata.OrderBy(b => b.BookTitle);
                    break;
                case "title_desc":
                    bookdata = bookdata.OrderByDescending(b => b.BookTitle);
                    break;
                case "genre_asc":
                    bookdata = bookdata.OrderBy(b => b.Genre);
                    break;
                case "genre_desc":
                    bookdata = bookdata.OrderByDescending(b => b.Genre);
                    break;
                case "default":
                    bookdata = bookdata.OrderByDescending(b => b.BookID);
                    break;
            }
            var Page = PageList<BookProduct>.Create(bookdata,pageNumber,pageSize);
            return View(Page);
        }
        [HttpGet]
        public async Task<IActionResult> Search(string stringSearch, int pageNumber = 1, int pageSize = 5)
        {
            if (pageNumber < 1) pageNumber = 1;
            var searchbook = await _bookRetriever.GetAllBooksAsync();
            var searchbookdata = searchbook.AsQueryable().Where(s => s.BookTitle!.ToLower().Contains(stringSearch.ToLower()) 
                || s.Genre!.Contains(stringSearch) || s.ISBN.ToString().Contains(stringSearch));
            var page = PageList<BookProduct>.Create(searchbookdata, pageNumber, pageSize);
            return View("Index", page); 
        }
        [HttpGet]
        public async Task<IActionResult> Add(int? authorid)
        {
            var existingAuthor = await _authorRetriever.GetAllAuthorsAsync();
            ViewBag.AuthorList = existingAuthor.Select(b => new SelectListItem
            {
                Value = b.ID.ToString(),
                Text = b.AuthorName,
                Selected = (authorid.HasValue && b.ID == authorid.Value) 
            }).ToList();
            ViewBag.AuthorExist = authorid;
            return View();
            
        }
        [HttpPost]
        public async Task<IActionResult> Add(BookProductViewModel model)
        {
            var bookexist = await _bookRetriever.GetAllBooksAsync();
            var newBook = model.BookTitle.Trim().ToLower();
            bool existance = bookexist.Any(b => !b.IsDeleted && b.BookTitle.Trim().ToLower() == newBook);
            if (existance)
            {
                ModelState.AddModelError("BookTitle", "Book already in the Library");
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            BookProduct dupbook = _mapper.Map<BookProduct>(model);
            await _bookRetriever.Add(dupbook);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var singleB = await _bookRetriever.GetAllBooksAsync(id);
            if (singleB == null)
            {
                return NotFound();
            }
            //var viewDataList = new List<BookProduct> { singleB };
            return View(singleB);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(List<BookProduct> editBooks)
        {
            var bookexist = await _bookRetriever.GetAllBooksAsync();
            for (int i = 0; i < editBooks.Count; i++)
            {
                
                var book = editBooks[i];
                var thisbook = book.BookTitle!.Trim().ToLower();
                bool existance = bookexist.Any(b => !b.IsDeleted &&
                                               b.BookID != book.BookID &&
                                               b.BookTitle!.Trim().ToLower() == thisbook);
                if (existance)
                {
                    ModelState.AddModelError($"[{i}].BookTitle", "Book already in the Library");
                }
            }
            if (!ModelState.IsValid)
            {
                return View(editBooks);
            }
            foreach (var books in editBooks)
            {
                await _bookRetriever.EditBook(books);
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> Deleted(int id)
        {
            await _bookRetriever.Delete(id);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult>BulkDelete(List<int> bookid)
        {
            
            if(bookid == null || bookid.Count==0)
            {
                return RedirectToAction("Index");
            }
            //var booktodelete = await _bookRetriever.GetAllBooksAsync();
            //var booktobedeleted = booktodelete.Where(b => bookid.Contains(b.BookID));
            //if(booktobedeleted.Any())
            //{
            foreach(var id in bookid)
                {
                    //book.IsDeleted = true;
                    await _bookRetriever.Delete(id);
                }
            
            //ViewBag.Deletion = bookid.Count != 0;
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> Publish(int id)
        {
            await _bookRetriever.Publish(id);
            return RedirectToAction("Index");
        }
    }
}
