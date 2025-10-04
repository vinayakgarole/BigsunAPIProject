using BigsunAPIProject.Models;

namespace BigsunAPIProject.Data
{
    public static class SeedData
    {
        public static async Task Initialize(LibraryContext context)
        {
            // Seed Books if table is empty
            if (!context.Books.Any())
            {
                context.Books.AddRange(
                    new Book
                    {
                        Title = "The Great Gatsby",
                        Author = "F. Scott Fitzgerald",
                        ISBN = "9780743273565",
                        PublishedYear = 1925,
                        AvailableCopies = 3
                    },
                    new Book
                    {
                        Title = "To Kill a Mockingbird",
                        Author = "Harper Lee",
                        ISBN = "9780061120084",
                        PublishedYear = 1960,
                        AvailableCopies = 2
                    },
                    new Book
                    {
                        Title = "1984",
                        Author = "George Orwell",
                        ISBN = "9780451524935",
                        PublishedYear = 1949,
                        AvailableCopies = 4
                    },
                    new Book
                    {
                        Title = "Pride and Prejudice",
                        Author = "Jane Austen",
                        ISBN = "9780141439518",
                        PublishedYear = 1813,
                        AvailableCopies = 3
                    },
                    new Book
                    {
                        Title = "The Hobbit",
                        Author = "J.R.R. Tolkien",
                        ISBN = "9780547928227",
                        PublishedYear = 1937,
                        AvailableCopies = 2
                    }
                );

                await context.SaveChangesAsync();
            }

            // Seed Members if table is empty
            if (!context.Members.Any())
            {
                context.Members.AddRange(
                    new Member
                    {
                        Name = "John Smith",
                        Email = "john.smith@email.com",
                        Phone = "123-456-7890"
                    },
                    new Member
                    {
                        Name = "Jane Doe",
                        Email = "jane.doe@email.com",
                        Phone = "123-456-7891"
                    },
                    new Member
                    {
                        Name = "Bob Johnson",
                        Email = "bob.johnson@email.com",
                        Phone = "123-456-7892"
                    }
                );

                await context.SaveChangesAsync();
            }
        }
    }
}
