using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLibrary.Data;
using SmartLibrary.SmartLibraryManagement.DTOs;
using SmartLibrary.SmartLibraryManagement.Models.Entities;

namespace SmartLibrary.Controllers
{
    
        [ApiController]
        [Route("api/[controller]")]
        public class FacultyController : ControllerBase
        {
            private readonly LibraryContext dbContext;

            public FacultyController(LibraryContext dbContext)
            {
                this.dbContext = dbContext;
            }

            [HttpGet]
            public IActionResult GetAllFaculty()
            {
                var allFaculty = dbContext.Faculties.ToList();
                return Ok(allFaculty);
            }


            [HttpGet]
            [Route("{id:int}")]
            public IActionResult GetFaculty(int id)
            {
                var faculty = dbContext.Faculties.Find(id);
                if (faculty == null)
                {
                    return NotFound();
                }
                return Ok(faculty);
            }

        [HttpPost]
        public IActionResult AddFaculty(FacultyDTO facultyDto)
        {
 
            {
                var facultyEntity = new Faculty()
                {

                    FacultyId = facultyDto.FacultyId,
                    FullName = facultyDto.FullName,
                    Email = facultyDto.Email,
                    Role = facultyDto.Role,


                };

                dbContext.Faculties.Add(facultyEntity);
                dbContext.SaveChanges();

                return Ok(facultyEntity);
            }
        }

            [HttpPut]
            [Route("{id:int}")]
            public IActionResult UpdateFaculty(int id, FacultyDTO updateFacultyDTO)
            {
                var getFaculty = dbContext.Faculties.Find(id);

                if (getFaculty == null)
                {
                    return NotFound("Faculty cannot be found");
                }

                getFaculty.FacultyId = updateFacultyDTO.FacultyId;

                dbContext.Entry(getFaculty).State = EntityState.Modified;
                dbContext.SaveChanges();

                var updatedFaculty = dbContext.Faculties.Find(id);
                return Ok(updatedFaculty);
            }

            [HttpDelete]
            [Route("{id:int}")]
            public IActionResult DeleteFaculty(int id)
            {
                var getFaculty = dbContext.Faculties.Find(id);

                if (getFaculty == null)
                {
                    return NotFound();
                }

                dbContext.Faculties.Remove(getFaculty);
                dbContext.SaveChanges();

                return Ok();
            }
        }
    }




