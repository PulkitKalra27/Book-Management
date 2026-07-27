using Book_Management.Infrastructure.IServices;
using Book_Management.Infrastructure.Services;
using Book_Management.Models;
using Book_Management.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Book_Management.Controllers
{
    public class AuthorController : Controller
    {
        private readonly IBookRetriever _bookretriever;
        private readonly IAuthorRetriever _authorRetriever;

        public AuthorController(IAuthorRetriever authorRetriever, IBookRetriever bookRetriever)
        {
            _bookretriever = bookRetriever;

            _authorRetriever = authorRetriever;
        }
        [HttpGet]
        public async Task<IActionResult> AuthorIndex(decimal? MinPrice, decimal? MaxPrice,string Sorting = "default", int pageNumber = 1, int pageSize = 5)
        {
            if (pageNumber < 1) pageNumber = 1;
            var authors = await _authorRetriever.GetAllAuthorsAsync();
            var books = await _bookretriever.GetAllBooksAsync();
            //var deletebook = books.
            var authordata = authors.Where(b => b.AuthorExist == true ).AsQueryable();
            switch (Sorting)
            {
                case "AuthorName_asc":
                    authordata = authordata.OrderBy(b => b.AuthorName);
                    break;
                case "AuthorName_desc":
                    authordata = authordata.OrderByDescending(b => b.AuthorName);
                    break;
                case "AuthorContry_asc":
                    authordata = authordata.OrderBy(b => b.AuthorContry);
                    break;
                case "AuthorContry_desc":
                    authordata = authordata.OrderByDescending(b => b.AuthorContry);
                    break;
                case "default":
                    authordata = authordata.OrderByDescending(b => b.ID);
                    break;

            }
            
            var Page = PageList<Author>.Created(authordata, pageNumber, pageSize, MinPrice, MaxPrice);

            return View(Page);
            
        }
        [HttpGet]
        public async Task<IActionResult> Search(decimal? MinPrice, decimal? MaxPrice, string stringSearch, int pageNumber = 1, int pageSize = 5)
        {
            if (pageNumber < 1) pageNumber = 1;
            var searchauthor = await _authorRetriever.GetAllAuthorsAsync();
            var searchauthordata = searchauthor.AsQueryable().Where(s => s.AuthorName!.Contains(stringSearch)
                || s.AuthorContry!.Contains(stringSearch) || s.AuthorNo.ToString().Contains(stringSearch));
            var page = PageList<Author>.Created(searchauthordata, pageNumber, pageSize, MinPrice, MaxPrice);
            return View("AuthorIndex", page);
        }
        [HttpGet]
        public async Task<IActionResult> AuthorAdd()
        {
            return View();

        }
        [HttpPost]
        public async Task<IActionResult> AuthorAdd(Author model)
        {
            var authexist = await _authorRetriever.GetAllAuthorsAsync();
            var newauthor = model.AuthorNo;
            bool existance = authexist.Any(a => a.AuthorExist && a.AuthorNo == newauthor);
            if (existance)
            {
                ModelState.AddModelError("AuthorNo", "Same Author number exist");
            }
            if(!ModelState.IsValid)
            {
                return View(model);
            }
            await _authorRetriever.AddAuthor(model);
            return RedirectToAction("AuthorIndex");
        }
        [HttpGet]
        public async Task<IActionResult> AuthorEdit(int id)
        {
            var singleA = await _authorRetriever.GetAuthorByIDAsync(id);
            if (singleA == null)
            {
                return NotFound();
            }
            var viewDataList = new List<Author> { singleA };
            //var allbooklist = await _bookretriever.GetAllBooksAsync();
            //ViewBag.BookList = allbooklist.Select(b => new SelectListItem
            //{
            //    Value = b.BookID.ToString(),
            //    Text = b.BookTitle
            //}).ToList();

            return View(viewDataList);
        }
        [HttpPost]
        public async Task<IActionResult> AuthorEdit(List<Author> editAuthor)
        {
            var authexist = await _authorRetriever.GetAllAuthorsAsync();
            for (int i   = 0; i < editAuthor.Count; i++)
            {

                var author = editAuthor[i];
                var authorno = author.AuthorNo;
                bool existance = authexist.Any(a => a.AuthorExist && a.AuthorNo == authorno);
                if (existance)
                {
                    ModelState.AddModelError($"[{i}].AuthorNo", "Same Author number exist");
                }
            }
            if (!ModelState.IsValid)
            {
                return View(editAuthor);
            }
            foreach (var auth in editAuthor)
            {
                await _authorRetriever.EditAuthor(auth);
            }
            return RedirectToAction("AuthorIndex");
        }
        //[HttpGet]
        //public async Task<IActionResult> AuthorDetails(int id)
        //{
        //    var singleA = await _authorRetriever.GetAuthorByIDAsync(id);
        //    if (singleA == null)
        //    {
        //        return NotFound();
        //    }
        //    var viewDataList = new List<Author> { singleA };

        //    return View(viewDataList);
        //}
        //[HttpPost]
        //public async Task<IActionResult> AuthorDetails(List<Author> editAuthor)
        //{
        //    foreach (var auth in editAuthor)
        //    {
        //        await _authorRetriever.EditAuthor(auth);
        //    }
        //    return RedirectToAction("AuthorIndex");
        //}
        [HttpPost]
        public async Task<IActionResult> BulkAuthorDelete(List<int> authorid)
        {
            if(authorid == null || authorid.Count == 0)
            {
                return RedirectToAction("AuthorIndex");
            }
            foreach(var id in authorid)
            {
                await _authorRetriever.DeleteAuthor(id);
            }
            return RedirectToAction("AuthorIndex");
        }
        [HttpPost]
        public async Task<IActionResult> Deleted(int id)
        {

            await _authorRetriever.DeleteAuthor(id);
            return RedirectToAction("AuthorIndex");
        }
        
    }
}
