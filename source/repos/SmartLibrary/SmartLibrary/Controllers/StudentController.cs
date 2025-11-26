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
    public class StudentController : ControllerBase
    {
        private readonly LibraryContext dbContext;

        public StudentController(LibraryContext dbContext)
        {
            this.dbContext = dbContext;
        }


        [HttpGet]
        public IActionResult GetAllStudents()
        {
            var allStudents = dbContext.Students.ToList();
            return Ok(allStudents);
        }


        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetStudent(int id)
        {
            var student = dbContext.Students.Find(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }


        [HttpPost]
        public IActionResult AddStudent(StudentDTO studentDto)
        {
            var studentEntity = new Student()
            {
                StudentId = studentDto.StudentId,
                StudentNumber = studentDto.StudentNumber,
                FullName = studentDto.FullName,
                Email = studentDto.Email,
                Role = studentDto.Role

            };

            dbContext.Students.Add(studentEntity);
            dbContext.SaveChanges();

            return Ok(studentEntity);
        }


        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateStudent(int id, StudentDTO updateStudentDTO)
        {
            var getStudent = dbContext.Students.Find(id);

            if (getStudent == null)
            {
                return NotFound("Student cannot be found");
            }

            getStudent.StudentId = updateStudentDTO.StudentId;
            getStudent.StudentNumber = updateStudentDTO.StudentNumber;

            dbContext.Entry(getStudent).State = EntityState.Modified;
            dbContext.SaveChanges();

            var updatedStudent = dbContext.Students.Find(id);
            return Ok(updatedStudent);
        }


        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteStudent(int id)
        {
            var getStudent = dbContext.Students.Find(id);

            if (getStudent == null)
            {
                return NotFound();
            }

            dbContext.Students.Remove(getStudent);
            dbContext.SaveChanges();

            return Ok();
        }
    }
}

