public static class LibrarySeeder
{
    // Inserts starter rows only when they do not already exist.
    public static async Task SeedAsync(LibraryContext context)
    {
        var authors = new[]
        {
            new Author { Id = 1, Name = "J.K. Rowling", Email = "jk@example.com" },
            new Author { Id = 2, Name = "George Orwell", Email = "orwell@example.com" },
            new Author { Id = 3, Name = "Mark Twain", Email = "twain@example.com" },
            new Author { Id = 4, Name = "Jane Austen", Email = "austen@example.com" },
            new Author { Id = 5, Name = "Leo Tolstoy", Email = "tolstoy@example.com" }
        };

        foreach (var author in authors)
        {
            if (await context.Authors.FindAsync(author.Id) is null)
            {
                context.Authors.Add(author);
            }
        }

        await context.SaveChangesAsync();

        var books = new[]
        {
            new Book
            {
                Id = 1,
                Title = "Harry Potter",
                Genre = "Fantasy",
                PublishedDate = new DateTime(1997, 6, 26),
                AuthorId = 1,
                IsActive = true
            },
            new Book
            {
                Id = 2,
                Title = "1984",
                Genre = "Dystopian",
                PublishedDate = new DateTime(1949, 6, 8),
                AuthorId = 2,
                IsActive = true
            },
            new Book
            {
                Id = 3,
                Title = "Animal Farm",
                Genre = "Political Satire",
                PublishedDate = new DateTime(1945, 8, 17),
                AuthorId = 2,
                IsActive = true
            },
            new Book
            {
                Id = 4,
                Title = "Tom Sawyer",
                Genre = "Adventure",
                PublishedDate = new DateTime(1876, 1, 1),
                AuthorId = 3,
                IsActive = true
            },
            new Book
            {
                Id = 5,
                Title = "Pride and Prejudice",
                Genre = "Romance",
                PublishedDate = new DateTime(1813, 1, 28),
                AuthorId = 4,
                IsActive = true
            },
            new Book
            {
                Id = 6,
                Title = "War and Peace",
                Genre = "Historical Fiction",
                PublishedDate = new DateTime(1869, 1, 1),
                AuthorId = 5,
                IsActive = true
            }
        };

        foreach (var book in books)
        {
            if (await context.Books.FindAsync(book.Id) is null)
            {
                context.Books.Add(book);
            }
        }

        await context.SaveChangesAsync();
    }
}
