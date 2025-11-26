using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLibrary.SmartLibraryManagement.DTOs;
using System.ComponentModel.DataAnnotations;

namespace SmartLibrary.SmartLibraryManagement.Models.Entities
{
public class Book
    {
        [Key]
        public int BookID { get; set; }
        public string Title { get; set; } 
        public string Author { get; set; }
        public int Year { get; set; }
        public string Category { get; set; }
        public bool IsAvailable { get; set; }
    }
}