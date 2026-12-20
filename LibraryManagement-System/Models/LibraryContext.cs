using System;
using System.Data.Entity;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LibraryManagement_System.Models
{
    public class LibraryContext : DbContext
    {
        public LibraryContext()
            : base("LibraryDBConnection")
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<User> Users { get; set; }
    }
}