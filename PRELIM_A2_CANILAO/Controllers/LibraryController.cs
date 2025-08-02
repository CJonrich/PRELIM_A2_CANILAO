using Microsoft.AspNetCore.Mvc;
using PRELIM_A2_CANILAO.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PRELIM_A2_CANILAO.Controllers
{
    public class LibraryController : Controller
    {
        private static List<Author> GetAuthors()
        {
            return new List<Author>
            {
                new Author { Id = 1, Name = "George Orwell", Biography = "Author of 1984" },
                new Author { Id = 2, Name = "Jane Austen", Biography = "Author of Pride and Prejudice" },
                new Author { Id = 3, Name = "J.K. Rowling", Biography = "Author of Harry Potter" },
                new Author { Id = 4, Name = "Mark Twain", Biography = "Author of Tom Sawyer" },
                new Author { Id = 5, Name = "Ernest Hemingway", Biography = "Author of The Old Man and the Sea" },
                new Author { Id = 6, Name = "Agatha Christie", Biography = "Queen of Mystery" },
                new Author { Id = 7, Name = "F. Scott Fitzgerald", Biography = "Author of The Great Gatsby" },
                new Author { Id = 8, Name = "Leo Tolstoy", Biography = "Author of War and Peace" },
                new Author { Id = 9, Name = "Charles Dickens", Biography = "Author of Oliver Twist" },
                new Author { Id = 10, Name = "Stephen King", Biography = "Master of Horror" }
            };
        }

        private static List<Book> GetBooks()
        {
            return new List<Book>
            {
                new Book { Id = 1, Title = "1984", ISBN = "ISBN-1", AuthorId = 1, Genre = "Dystopian" },
                new Book { Id = 2, Title = "Animal Farm", ISBN = "ISBN-2", AuthorId = 1, Genre = "Satire" },

                new Book { Id = 3, Title = "Pride and Prejudice", ISBN = "ISBN-3", AuthorId = 2, Genre = "Romance" },

                new Book { Id = 4, Title = "Harry Potter 1", ISBN = "ISBN-4", AuthorId = 3, Genre = "Fantasy" },
                new Book { Id = 5, Title = "Harry Potter 2", ISBN = "ISBN-5", AuthorId = 3, Genre = "Fantasy" },

                new Book { Id = 6, Title = "Tom Sawyer", ISBN = "ISBN-6", AuthorId = 4, Genre = "Adventure" },
                new Book { Id = 7, Title = "Huckleberry Finn", ISBN = "ISBN-7", AuthorId = 4, Genre = "Adventure" },
                new Book { Id = 8, Title = "Life on the Mississippi", ISBN = "ISBN-8", AuthorId = 4, Genre = "Travel" },

                new Book { Id = 9, Title = "The Old Man and the Sea", ISBN = "ISBN-9", AuthorId = 5, Genre = "Drama" },
                new Book { Id = 10, Title = "A Farewell to Arms", ISBN = "ISBN-10", AuthorId = 5, Genre = "War" },

                new Book { Id = 11, Title = "Murder on the Orient Express", ISBN = "ISBN-11", AuthorId = 6, Genre = "Mystery" },
                new Book { Id = 12, Title = "And Then There Were None", ISBN = "ISBN-12", AuthorId = 6, Genre = "Mystery" },

                new Book { Id = 13, Title = "The Great Gatsby", ISBN = "ISBN-13", AuthorId = 7, Genre = "Tragedy" },

                new Book { Id = 14, Title = "War and Peace", ISBN = "ISBN-14", AuthorId = 8, Genre = "Historical" },
                new Book { Id = 15, Title = "Anna Karenina", ISBN = "ISBN-15", AuthorId = 8, Genre = "Drama" },

                new Book { Id = 16, Title = "Oliver Twist", ISBN = "ISBN-16", AuthorId = 9, Genre = "Drama" },
                new Book { Id = 17, Title = "A Tale of Two Cities", ISBN = "ISBN-17", AuthorId = 9, Genre = "Historical" },

                new Book { Id = 18, Title = "It", ISBN = "ISBN-18", AuthorId = 10, Genre = "Horror" },
                new Book { Id = 19, Title = "The Shining", ISBN = "ISBN-19", AuthorId = 10, Genre = "Horror" },
                new Book { Id = 20, Title = "Carrie", ISBN = "ISBN-20", AuthorId = 10, Genre = "Horror" },
            };
        }

        private static List<User> GetUsers(List<Book> books)
        {
            return new List<User>
            {
                new User {
                    Id = 1, Username = "kael", Email = "kael.rivera21@gmail.com", BorrowedBooks = new List<BorrowedBook> {
                        new BorrowedBook { Book = books[0], DateBorrowed = DateTime.Now.AddDays(-5), DateReturned = DateTime.Now.AddDays(-2) }
                    }
                },
                new User {
                    Id = 2, Username = "denisse", Email = "denisse.palermo22@yahoo.com", BorrowedBooks = new List<BorrowedBook> {
                        new BorrowedBook { Book = books[1], DateBorrowed = DateTime.Now.AddDays(-10) },
                        new BorrowedBook { Book = books[2], DateBorrowed = DateTime.Now.AddDays(-8), DateReturned = DateTime.Now.AddDays(-3) }
                    }
                },
                new User {
                    Id = 3, Username = "jericho", Email = "jericho_vibe98@outlook.com", BorrowedBooks = new List<BorrowedBook> {
                        new BorrowedBook { Book = books[3], DateBorrowed = DateTime.Now.AddDays(-2) }
                    }
                },
                new User {
                    Id = 4, Username = "mariz", Email = "mariz.estrada99@gmail.com", BorrowedBooks = new List<BorrowedBook> {
                        new BorrowedBook { Book = books[4], DateBorrowed = DateTime.Now.AddDays(-3), DateReturned = DateTime.Now.AddDays(-1) }
                    }
                },
                new User {
                    Id = 5, Username = "felix", Email = "felix_ayala14@hotmail.com", BorrowedBooks = new List<BorrowedBook> {
                        new BorrowedBook { Book = books[5], DateBorrowed = DateTime.Now.AddDays(-6) },
                        new BorrowedBook { Book = books[6], DateBorrowed = DateTime.Now.AddDays(-1), DateReturned = DateTime.Now }
                    }
                },
                new User {
                    Id = 6, Username = "annalyn", Email = "annalyn.lopez77@yahoo.com", BorrowedBooks = new List<BorrowedBook> {
                        new BorrowedBook { Book = books[7], DateBorrowed = DateTime.Now.AddDays(-4) },
                        new BorrowedBook { Book = books[8], DateBorrowed = DateTime.Now.AddDays(-9), DateReturned = DateTime.Now.AddDays(-5) },
                        new BorrowedBook { Book = books[9], DateBorrowed = DateTime.Now.AddDays(-10) }
                    }
                },
                new User {
                    Id = 7, Username = "lorenzo", Email = "lorenzo.marcelo24@gmail.com", BorrowedBooks = new List<BorrowedBook> {
                        new BorrowedBook { Book = books[10], DateBorrowed = DateTime.Now.AddDays(-2) }
                    }
                },
                new User {
                    Id = 8, Username = "tricia", Email = "tricia.fernandez55@live.com", BorrowedBooks = new List<BorrowedBook> {
                        new BorrowedBook { Book = books[11], DateBorrowed = DateTime.Now.AddDays(-7), DateReturned = DateTime.Now.AddDays(-2) }
                    }
                },
                new User {
                    Id = 9, Username = "daryl", Email = "daryl.castillo03@gmail.com", BorrowedBooks = new List<BorrowedBook> {
                        new BorrowedBook { Book = books[12], DateBorrowed = DateTime.Now.AddDays(-1) }
                    }
                },
                new User {
                    Id = 10, Username = "rina", Email = "rina_mendoza81@outlook.com", BorrowedBooks = new List<BorrowedBook> {
                        new BorrowedBook { Book = books[13], DateBorrowed = DateTime.Now.AddDays(-5), DateReturned = DateTime.Now.AddDays(-1) },
                        new BorrowedBook { Book = books[14], DateBorrowed = DateTime.Now.AddDays(-2) }
                    }
                },
            };
        }

        public IActionResult Index()
        {
            var authors = GetAuthors();
            var books = GetBooks();
            var users = GetUsers(books);

            foreach (var user in users)
            {
                foreach (var b in user.BorrowedBooks)
                {
                    b.Book.IsBorrowed = true;
                }
            }

            var library = new Library
            {
                Location = "Main Branch",
                ListOfAuthors = authors,
                ListOfBooks = books,
                ListOfUsers = users
            };

            return View("~/Views/Home/Index.cshtml", library);
        }

        public IActionResult Borrowed()
        {
            var authors = GetAuthors();
            var books = GetBooks();
            var users = GetUsers(books);

            foreach (var user in users)
            {
                foreach (var b in user.BorrowedBooks)
                {
                    b.Book.IsBorrowed = true;
                }
            }

            var library = new Library
            {
                Location = "Main Branch",
                ListOfAuthors = authors,
                ListOfBooks = books,
                ListOfUsers = users
            };

            return View("~/Views/NewFolder/Index.cshtml", library);
        }
    }
}
