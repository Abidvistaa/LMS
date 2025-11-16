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
        private readonly IRepository<Book> _repository;

        public BookService(IRepository<Book> repository)
        {
            _repository = repository;
        }
        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            try
            {
                var list = await _repository.GetAllAsync();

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
                var book = await _repository.GetByIdAsync(id);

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
                obj.ISBN = Guid.NewGuid().ToString("N");
                await _repository.AddAsync(obj);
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
                var obj = await _repository.GetByIdAsync(id);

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

                await _repository.UpdateAsync(obj);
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
                var obj = await _repository.GetByIdAsync(id);

                if (obj == null)
                    throw new KeyNotFoundException($"Book with ID {id} not found.");

                await _repository.DeleteAsync(id);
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
