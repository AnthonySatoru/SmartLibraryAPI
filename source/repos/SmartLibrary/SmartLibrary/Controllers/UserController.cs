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
    public class UserController : ControllerBase
    {
        private readonly LibraryContext dbContext;

        public UserController(LibraryContext dbContext)
        {
            this.dbContext = dbContext;
        }


        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var allUsers = dbContext.Users.ToList();
            return Ok(allUsers);
        }

        
        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetUser(int id)
        {
            var user = dbContext.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        
        [HttpPost]
        public IActionResult AddUser(UserDTO userDto)
        {
            var userEntity = new User()
            {
                UserId = userDto.UserId,
                FullName = userDto.FullName,
                Email = userDto.Email,
                Role = userDto.Role,
            };

            dbContext.Users.Add(userEntity);
            dbContext.SaveChanges();

            return Ok(userEntity);
        }

     
        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateUser(int id, UserDTO updateUserDTO)
        {
            var getUser = dbContext.Users.Find(id);

            if (getUser == null)
            {
                return NotFound("User cannot be found");
            }

            getUser.UserId = updateUserDTO.UserId;
            getUser.FullName = updateUserDTO.FullName;
            getUser.Email = updateUserDTO.Email;
            getUser.Role = updateUserDTO.Role;

            dbContext.Entry(getUser).State = EntityState.Modified;
            dbContext.SaveChanges();

            var updatedUser = dbContext.Users.Find(id);
            return Ok(updatedUser);
        }

       
        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteUser(int id)
        {
            var getUser = dbContext.Users.Find(id);

            if (getUser == null)
            {
                return NotFound();
            }

            dbContext.Users.Remove(getUser);
            dbContext.SaveChanges();

            return Ok();
        }
    }
}


