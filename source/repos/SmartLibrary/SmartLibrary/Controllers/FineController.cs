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
    public class FineController : ControllerBase
    {
        private readonly LibraryContext dbContext;

        public FineController(LibraryContext dbContext)
        {
            this.dbContext = dbContext;
        }


        [HttpGet]
        public IActionResult GetAllFines()
        {
            var allFines = dbContext.Fines.ToList();
            return Ok(allFines);
        }

    
        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetFine(int id)
        {
            var fine = dbContext.Fines.Find(id);
            if (fine == null)
            {
                return NotFound();
            }
            return Ok(fine);
        }

       
        [HttpPost]
        public IActionResult AddFine(FineDTO fineDto)
        {
            var fineEntity = new Fine()
            {
                FineId = fineDto.FineId,
                LoanId = fineDto.LoanId,
                Amount = fineDto.Amount,
                Paid = fineDto.Paid
            };

            dbContext.Fines.Add(fineEntity);
            dbContext.SaveChanges();

            return Ok(fineEntity);
        }

      
        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateFine(int id, FineDTO updateFineDTO)
        {
            var getFine = dbContext.Fines.Find(id);

            if (getFine == null)
            {
                return NotFound("Fine cannot be found");
            }

            getFine.FineId = updateFineDTO.FineId;
            getFine.LoanId = updateFineDTO.LoanId;
            getFine.Amount = updateFineDTO.Amount;
            getFine.Paid = updateFineDTO.Paid;

            dbContext.Entry(getFine).State = EntityState.Modified;
            dbContext.SaveChanges();

            var updatedFine = dbContext.Fines.Find(id);
            return Ok(updatedFine);
        }

        
        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteFine(int id)
        {
            var getFine = dbContext.Fines.Find(id);

            if (getFine == null)
            {
                return NotFound();
            }

            dbContext.Fines.Remove(getFine);
            dbContext.SaveChanges();

            return Ok();
        }
    }
}

