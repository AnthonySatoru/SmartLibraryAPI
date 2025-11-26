using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLibrary.Data;
using SmartLibrary.SmartLibraryManagement.DTOs;
using SmartLibrary.SmartLibraryManagement.Models.Entities;

namespace SmartLibrary.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly LibraryContext dbContext;

        public BooksController(LibraryContext dbContext)
        {
            this.dbContext = dbContext;
        }


        [HttpGet]
        public IActionResult GetAllBooks()
        {
            var allbooks = dbContext.Books.ToList();

            return Ok(allbooks);
        }

        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetBook(int id)
        {
            var book = dbContext.Books.Find(id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        [HttpPost]
        public IActionResult Book(BookDTO BookDto)
        {
            var BookEntity = new Book()
            {
                Title = BookDto.Title,
                Author = BookDto.Author,
                Year = BookDto.Year,
                Category = BookDto.Category,
                IsAvailable = BookDto.IsAvailable,
            };

            dbContext.Books.Add(BookEntity);
            dbContext.SaveChanges();

            return Ok(BookEntity);
        }

        [HttpPut]
        public IActionResult UpdateBook(int id, BookDTO updateBookDTO)
        {

            var getBook = dbContext.Books.Find(id);

            if (getBook is null)
            {
                return NotFound("Book Cannot Be Found");
            }
            getBook.Title = updateBookDTO.Title;
            getBook.Author = updateBookDTO.Author;
            getBook.Year = updateBookDTO.Year;
            getBook.Category = updateBookDTO.Category;
            getBook.IsAvailable = updateBookDTO.IsAvailable;

            dbContext.Entry(getBook).State = EntityState.Modified;

            dbContext.SaveChanges();
            var getNewBook = dbContext.Books.Find(id);


            return Ok(getNewBook);
        }
        [HttpDelete]
        public IActionResult DeleteBook(int id)
        {
            var getBook = dbContext.Books.Find(id);
            
            if (getBook is null)
            {
                return NotFound();
            }
            dbContext.Books.Remove(getBook);
            dbContext.SaveChanges();

            return Ok();
        }

    }
}

