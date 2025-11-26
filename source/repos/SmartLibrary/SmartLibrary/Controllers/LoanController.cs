using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using SmartLibrary.Data;
using SmartLibrary.SmartLibraryManagement.DTOs;
using SmartLibrary.SmartLibraryManagement.Models.Entities;

namespace SmartLibrary.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanController : ControllerBase
    {
        private readonly LibraryContext dbContext;

        public LoanController(LibraryContext dbContext)
        {
            this.dbContext = dbContext;
        }


        [HttpGet]
        public IActionResult GetAllLoans()
        {
            var allLoans = dbContext.Loans.ToList();
            return Ok(allLoans);
        }

       
        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetLoan(int id)
        {
            var loan = dbContext.Loans.Find(id);
            if (loan == null)
            {
                return NotFound();
            }
            return Ok(loan);
        }

       
        [HttpPost]
        public IActionResult AddLoan(LoanDTO loanDto)
        {
            var loanEntity = new Loan()
            {
                FineId = loanDto.FineId,
                LoanId = loanDto.LoanId,
                BookId = loanDto.BookId,
                UserId = loanDto.UserId,
                BorrowedAt = loanDto.BorrowedAt,
                DueAt = loanDto.DueAt,
                ReturnedAt = loanDto.ReturnedAt,
                UserRole = loanDto.UserRole,
                UserName = loanDto.UserName,    
            };

            dbContext.Loans.Add(loanEntity);
            dbContext.SaveChanges();

            return Ok(loanEntity);
        }

        
        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateLoan(int id, LoanDTO updateLoanDTO)
        {
            var getLoan = dbContext.Loans.Find(id);

            if (getLoan == null)
            {
                return NotFound("Loan cannot be found");
            }

            getLoan.FineId = updateLoanDTO.FineId;
            getLoan.LoanId = updateLoanDTO.LoanId;
            getLoan.BookId = updateLoanDTO.BookId;
            getLoan.UserId = updateLoanDTO.UserId;
            getLoan.BorrowedAt = updateLoanDTO.BorrowedAt;
            getLoan.DueAt = updateLoanDTO.DueAt;
            getLoan.ReturnedAt = updateLoanDTO.ReturnedAt;
            dbContext.Entry(getLoan).State = EntityState.Modified;
            dbContext.SaveChanges();

            var updatedLoan = dbContext.Loans.Find(id);
            return Ok(updatedLoan);
        }

        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteLoan(int id)
        {
            var getLoan = dbContext.Loans.Find(id);

            if (getLoan == null)
            {
                return NotFound();
            }

            dbContext.Loans.Remove(getLoan);
            dbContext.SaveChanges();

            return Ok();
        }
    }
}

    
