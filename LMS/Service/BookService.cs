using LMS.Model;
using LMS.Repository;
using static LMS.Common.CustomError;

namespace LMS.Service
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetAllAsync();
        Task<Book> GetByIdAsync(int id);
        Task AddAsync(Book obj);
        Task UpdateAsync(int id, Book obj);
        Task DeleteAsync(int id);
    }
    public class BookService : IBookService
    {
        private readonly IRepository<Book> _bookRepository;
        private readonly IRepository<Borrow> _borrowRepository;

        public BookService(IRepository<Book> bookRepository, IRepository<Borrow> borrowRepository)
        {
            _bookRepository = bookRepository;
            _borrowRepository = borrowRepository;
        }
        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            try
            {
                var list = await _bookRepository.GetAllAsync();

                if (list == null || !list.Any())
                    throw new AppCustomException("No books found.");

                return list;
            }
            catch(AppCustomException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to retrieve book list: ", ex);
            }
        }
        public async Task<Book> GetByIdAsync(int id)
        {
            try
            {
                var book = await _bookRepository.GetByIdAsync(id);

                if (book == null)
                    throw new KeyNotFoundException($"Book with ID {id} not found.");

                return book;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch(Exception ex)
            {
                throw new Exception("Failed to retrieve book: ", ex);
            }
        }
        public async Task AddAsync(Book obj)
        {
            try
            {
                if (obj.CopiesAvailable < 1)
                    throw new AppCustomException("Book copy can not be 0 when adding a new book");

                obj.ISBN = Guid.NewGuid().ToString("N");
                await _bookRepository.AddAsync(obj);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the book", ex);
            }
        }

        public async Task UpdateAsync(int id, Book model)
        {
            try
            {
                var obj = await _bookRepository.GetByIdAsync(id);

                if (obj == null)
                    throw new KeyNotFoundException($"Book with ID {id} not found.");

                // Update properties
                obj.Title = model.Title;
                obj.Author = model.Author;
                obj.ISBN = model.ISBN;
                obj.Category = model.Category;
                obj.CopiesAvailable = model.CopiesAvailable;
                obj.PublishedYear = model.PublishedYear;
                obj.Status = model.Status;

                await _bookRepository.UpdateAsync(obj);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while updating the book.", ex);
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var obj = await _bookRepository.GetByIdAsync(id);
                if (obj == null)
                    throw new KeyNotFoundException($"Book with ID {id} not found.");

                var checkExistingBookIdInBorrow = (await _borrowRepository.GetAllAsync())
                    .Where(x=>x.BookId == obj.BookId).Any();

                if(checkExistingBookIdInBorrow)
                    throw new AppCustomException($"You can't delete! Book with ID {id} already created dependency with Borrow.");

                await _bookRepository.DeleteAsync(id);
            }
            catch (AppCustomException)
            {
                throw;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while deleting the book: ", ex);
            }
        }

    }
}
