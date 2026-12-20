using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagement_System.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; }

        [Required]
        [StringLength(150)]
        public string Author { get; set; }

        [StringLength(100)]
        public string Genre { get; set; }

        [StringLength(20)]
        public string ISBN { get; set; }

        public string Description { get; set; }

        [StringLength(50)]
        public string Availability { get; set; }
    }
}