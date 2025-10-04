using BigsunAPIProject.Data;
using BigsunAPIProject.DTOs;
using BigsunAPIProject.Models;
using Microsoft.EntityFrameworkCore;

namespace BigsunAPIProject.Services
{
    public interface ILibraryService
    {
        // Book operations
        Task<Book> AddBookAsync(CreateBookDto bookDto);
        Task<IEnumerable<BookDto>> GetAllBooksAsync();
        Task<Book?> GetBookByIdAsync(int id);

        // Member operations
        Task<Member> AddMemberAsync(CreateMemberDto memberDto);
        Task<Member?> GetMemberByIdAsync(int id);

        // Borrow operations
        Task<BorrowRecord> BorrowBookAsync(BorrowBookDto borrowDto);
        Task<BorrowRecord> ReturnBookAsync(ReturnBookDto returnDto);
        Task<IEnumerable<BorrowRecordDto>> GetBorrowRecordsByMemberAsync(int memberId);

        // Report operations
        Task<IEnumerable<BookDto>> GetTopBorrowedBooksAsync();
        Task<IEnumerable<BorrowRecordDto>> GetOverdueBooksAsync();
        Task<IEnumerable<OverdueBookSPResult>> GetOverdueBooksFromStoredProcedureAsync();
    }

    public class LibraryService : ILibraryService
    {
        private readonly LibraryContext _context;
        private readonly ILogger<LibraryService> _logger;

        public LibraryService(LibraryContext context, ILogger<LibraryService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Book> AddBookAsync(CreateBookDto bookDto)
        {
            try
            {
                // Check if ISBN already exists
                var existingBook = await _context.Books
                    .FirstOrDefaultAsync(b => b.ISBN == bookDto.ISBN);

                if (existingBook != null)
                {
                    throw new InvalidOperationException($"A book with ISBN '{bookDto.ISBN}' already exists.");
                }

                var book = new Book
                {
                    Title = bookDto.Title,
                    Author = bookDto.Author,
                    ISBN = bookDto.ISBN,
                    PublishedYear = bookDto.PublishedYear,
                    AvailableCopies = bookDto.AvailableCopies
                };

                _context.Books.Add(book);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Book added successfully: {BookId}", book.BookId);
                return book;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding book with ISBN: {ISBN}", bookDto.ISBN);
                throw;
            }
        }

        public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
        {
            try
            {
                var books = await _context.Books
                    .OrderBy(b => b.Title)
                    .Select(b => new BookDto
                    {
                        BookId = b.BookId,
                        Title = b.Title,
                        Author = b.Author,
                        ISBN = b.ISBN,
                        PublishedYear = b.PublishedYear,
                        AvailableCopies = b.AvailableCopies,
                        CreatedDate = b.CreatedDate
                    })
                    .ToListAsync();

                return books;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all books");
                throw;
            }
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _context.Books.FindAsync(id);
        }

        public async Task<Member> AddMemberAsync(CreateMemberDto memberDto)
        {
            try
            {
                // Check if email already exists
                var existingMember = await _context.Members
                    .FirstOrDefaultAsync(m => m.Email == memberDto.Email);

                if (existingMember != null)
                {
                    throw new InvalidOperationException($"A member with email '{memberDto.Email}' already exists.");
                }

                var member = new Member
                {
                    Name = memberDto.Name,
                    Email = memberDto.Email,
                    Phone = memberDto.Phone
                };

                _context.Members.Add(member);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Member added successfully: {MemberId}", member.MemberId);
                return member;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding member with email: {Email}", memberDto.Email);
                throw;
            }
        }

        public async Task<Member?> GetMemberByIdAsync(int id)
        {
            return await _context.Members.FindAsync(id);
        }

        public async Task<BorrowRecord> BorrowBookAsync(BorrowBookDto borrowDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Check if book exists and has available copies
                var book = await _context.Books.FindAsync(borrowDto.BookId);
                if (book == null)
                    throw new InvalidOperationException("Book not found.");

                if (book.AvailableCopies <= 0)
                    throw new InvalidOperationException("No available copies of this book.");

                // Check if member exists
                var member = await _context.Members.FindAsync(borrowDto.MemberId);
                if (member == null)
                    throw new InvalidOperationException("Member not found.");

                // Check if member already has this book borrowed and not returned
                var existingBorrow = await _context.BorrowRecords
                    .FirstOrDefaultAsync(br =>
                        br.MemberId == borrowDto.MemberId &&
                        br.BookId == borrowDto.BookId &&
                        !br.IsReturned);

                if (existingBorrow != null)
                    throw new InvalidOperationException("Member already has this book borrowed.");

                // Create borrow record
                var borrowRecord = new BorrowRecord
                {
                    MemberId = borrowDto.MemberId,
                    BookId = borrowDto.BookId,
                    DueDate = DateTime.UtcNow.AddDays(14) // 2 weeks borrow period
                };

                // Update book availability
                book.AvailableCopies--;

                _context.BorrowRecords.Add(borrowRecord);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation("Book borrowed successfully: BookId={BookId}, MemberId={MemberId}",
                    borrowDto.BookId, borrowDto.MemberId);

                return borrowRecord;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error borrowing book for MemberId: {MemberId}, BookId: {BookId}",
                    borrowDto.MemberId, borrowDto.BookId);
                throw;
            }
        }

        public async Task<BorrowRecord> ReturnBookAsync(ReturnBookDto returnDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var borrowRecord = await _context.BorrowRecords
                    .Include(br => br.Book)
                    .FirstOrDefaultAsync(br => br.BorrowId == returnDto.BorrowId && !br.IsReturned);

                if (borrowRecord == null)
                    throw new InvalidOperationException("Borrow record not found or already returned.");

                // Update borrow record
                borrowRecord.IsReturned = true;
                borrowRecord.ReturnDate = DateTime.UtcNow;

                // Update book availability
                borrowRecord.Book.AvailableCopies++;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation("Book returned successfully: BorrowId={BorrowId}", returnDto.BorrowId);
                return borrowRecord;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error returning book for BorrowId: {BorrowId}", returnDto.BorrowId);
                throw;
            }
        }

        public async Task<IEnumerable<BorrowRecordDto>> GetBorrowRecordsByMemberAsync(int memberId)
        {
            try
            {
                var borrowRecords = await _context.BorrowRecords
                    .Where(br => br.MemberId == memberId)
                    .Include(br => br.Book)
                    .Include(br => br.Member)
                    .OrderByDescending(br => br.BorrowDate)
                    .Select(br => new BorrowRecordDto
                    {
                        BorrowId = br.BorrowId,
                        MemberId = br.MemberId,
                        MemberName = br.Member.Name,
                        BookId = br.BookId,
                        BookTitle = br.Book.Title,
                        BorrowDate = br.BorrowDate,
                        ReturnDate = br.ReturnDate,
                        IsReturned = br.IsReturned,
                        DueDate = br.DueDate
                    })
                    .ToListAsync();

                return borrowRecords;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving borrow records for MemberId: {MemberId}", memberId);
                throw;
            }
        }

        public async Task<IEnumerable<BookDto>> GetTopBorrowedBooksAsync()
        {
            try
            {
                var topBooks = await _context.Books
                    .Select(b => new
                    {
                        Book = b,
                        BorrowCount = b.BorrowRecords.Count
                    })
                    .OrderByDescending(x => x.BorrowCount)
                    .Take(5)
                    .Select(x => new BookDto
                    {
                        BookId = x.Book.BookId,
                        Title = x.Book.Title,
                        Author = x.Book.Author,
                        ISBN = x.Book.ISBN,
                        PublishedYear = x.Book.PublishedYear,
                        AvailableCopies = x.Book.AvailableCopies,
                        CreatedDate = x.Book.CreatedDate
                    })
                    .ToListAsync();

                return topBooks;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving top borrowed books");
                throw;
            }
        }

        public async Task<IEnumerable<BorrowRecordDto>> GetOverdueBooksAsync()
        {
            try
            {
                var overdueBooks = await _context.BorrowRecords
                    .Where(br => !br.IsReturned && br.DueDate < DateTime.UtcNow)
                    .Include(br => br.Book)
                    .Include(br => br.Member)
                    .Select(br => new BorrowRecordDto
                    {
                        BorrowId = br.BorrowId,
                        MemberId = br.MemberId,
                        MemberName = br.Member.Name,
                        BookId = br.BookId,
                        BookTitle = br.Book.Title,
                        BorrowDate = br.BorrowDate,
                        DueDate = br.DueDate,
                        IsReturned = br.IsReturned
                    })
                    .ToListAsync();

                return overdueBooks;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving overdue books");
                throw;
            }
        }

        public async Task<IEnumerable<OverdueBookSPResult>> GetOverdueBooksFromStoredProcedureAsync()
        {
            try
            {
                var result = await _context.Database
                    .SqlQueryRaw<OverdueBookSPResult>("EXEC GetOverdueBooks")
                    .ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing GetOverdueBooks stored procedure");
                throw;
            }
        }
    }
}