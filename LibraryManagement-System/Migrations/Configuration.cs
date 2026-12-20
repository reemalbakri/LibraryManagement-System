
namespace LibraryManagement_System.Migrations
{
    using System.Collections.Generic;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration :
        DbMigrationsConfiguration<LibraryManagement_System.Models.LibraryContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }


        protected override void Seed(
            LibraryManagement_System.Models.LibraryContext context)
        {
            var books = new List<LibraryManagement_System.Models.Book>
    {
        // Romance
        new LibraryManagement_System.Models.Book
        {
            Title = "Pride and Prejudice",
            Author = "Jane Austen",
            Genre = "Romance",
            ISBN = "9780141439518",
            Description = "A timeless story of love, first impressions, and second chances.",
            Availability = "Available"
        },
        new LibraryManagement_System.Models.Book
        {
            Title = "Jane Eyre",
            Author = "Charlotte Bronte",
            Genre = "Romance",
            ISBN = "9780141441146",
            Description = "A young woman's journey toward independence and belonging.",
            Availability = "Available"
        },

        // Mystery
        new LibraryManagement_System.Models.Book
        {
            Title = "The Adventures of Sherlock Holmes",
            Author = "Arthur Conan Doyle",
            Genre = "Mystery",
            ISBN = "9780140439083",
            Description = "Follow the famous detective as he solves curious mysteries.",
            Availability = "Available"
        },
        new LibraryManagement_System.Models.Book
        {
            Title = "Murder on the Orient Express",
            Author = "Agatha Christie",
            Genre = "Mystery",
            ISBN = "9780062073501",
            Description = "A mysterious journey where every passenger has a secret.",
            Availability = "Available"
        },

        // Fantasy
        new LibraryManagement_System.Models.Book
        {
            Title = "The Hobbit",
            Author = "J.R.R. Tolkien",
            Genre = "Fantasy",
            ISBN = "9780547928227",
            Description = "An unexpected adventure through a world of dragons and wonder.",
            Availability = "Available"
        },
        new LibraryManagement_System.Models.Book
        {
            Title = "Alice's Adventures in Wonderland",
            Author = "Lewis Carroll",
            Genre = "Fantasy",
            ISBN = "9780141439761",
            Description = "A curious adventure in a wonderfully strange world.",
            Availability = "Available"
        },

        // History
        new LibraryManagement_System.Models.Book
        {
            Title = "The Diary of a Young Girl",
            Author = "Anne Frank",
            Genre = "History",
            ISBN = "9780553296983",
            Description = "A personal account written during a difficult period in history.",
            Availability = "Available"
        },
        new LibraryManagement_System.Models.Book
        {
            Title = "Guns, Germs, and Steel",
            Author = "Jared Diamond",
            Genre = "History",
            ISBN = "9780393317558",
            Description = "An exploration of how geography and history shaped societies.",
            Availability = "Available"
        },

        // Science Fiction
        new LibraryManagement_System.Models.Book
        {
            Title = "1984",
            Author = "George Orwell",
            Genre = "Science Fiction",
            ISBN = "9780451524935",
            Description = "A thought-provoking novel about power, freedom, and society.",
            Availability = "Available"
        },
        new LibraryManagement_System.Models.Book
        {
            Title = "Dune",
            Author = "Frank Herbert",
            Genre = "Science Fiction",
            ISBN = "9780441172719",
            Description = "An epic journey across a mysterious desert planet.",
            Availability = "Available"
        },

        // Adventure
        new LibraryManagement_System.Models.Book
        {
            Title = "Treasure Island",
            Author = "Robert Louis Stevenson",
            Genre = "Adventure",
            ISBN = "9780141321004",
            Description = "A voyage filled with pirates and hidden treasure.",
            Availability = "Available"
        },
        new LibraryManagement_System.Models.Book
        {
            Title = "Around the World in Eighty Days",
            Author = "Jules Verne",
            Genre = "Adventure",
            ISBN = "9780140449068",
            Description = "An exciting race around the world against time.",
            Availability = "Available"
        },

        // Horror
        new LibraryManagement_System.Models.Book
        {
            Title = "Frankenstein",
            Author = "Mary Shelley",
            Genre = "Horror",
            ISBN = "9780486282114",
            Description = "A classic gothic tale exploring ambition and responsibility.",
            Availability = "Available"
        },
        new LibraryManagement_System.Models.Book
        {
            Title = "Dracula",
            Author = "Bram Stoker",
            Genre = "Horror",
            ISBN = "9780141439846",
            Description = "A classic gothic story filled with mystery and suspense.",
            Availability = "Available"
        },

        // Classics
        new LibraryManagement_System.Models.Book
        {
            Title = "The Great Gatsby",
            Author = "F. Scott Fitzgerald",
            Genre = "Classics",
            ISBN = "9780743273565",
            Description = "A portrait of dreams, wealth, and the pursuit of happiness.",
            Availability = "Available"
        },
        new LibraryManagement_System.Models.Book
        {
            Title = "Little Women",
            Author = "Louisa May Alcott",
            Genre = "Classics",
            ISBN = "9780147514011",
            Description = "The lives, dreams, and adventures of four sisters.",
            Availability = "Available"
        },

        // Self-Development
        new LibraryManagement_System.Models.Book
        {
            Title = "Atomic Habits",
            Author = "James Clear",
            Genre = "Self-Development",
            ISBN = "9780735211292",
            Description = "Practical ideas for building better habits.",
            Availability = "Available"
        },
        new LibraryManagement_System.Models.Book
        {
            Title = "How to Win Friends and Influence People",
            Author = "Dale Carnegie",
            Genre = "Self-Development",
            ISBN = "9780671027032",
            Description = "Classic advice on communication and relationships.",
            Availability = "Available"
        },

        // Biography
        new LibraryManagement_System.Models.Book
        {
            Title = "Long Walk to Freedom",
            Author = "Nelson Mandela",
            Genre = "Biography",
            ISBN = "9780316548182",
            Description = "The life story and journey of Nelson Mandela.",
            Availability = "Available"
        },
        new LibraryManagement_System.Models.Book
        {
            Title = "Steve Jobs",
            Author = "Walter Isaacson",
            Genre = "Biography",
            ISBN = "9781451648546",
            Description = "A biography exploring the life and work of Steve Jobs.",
            Availability = "Available"
        }
    };

            foreach (var book in books)
            {
                if (!context.Books.Any(b => b.ISBN == book.ISBN))
                {
                    context.Books.Add(book);
                }
            }

            context.SaveChanges();
        }

    }
}
