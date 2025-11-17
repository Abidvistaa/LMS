using LMS.Model;
using LMS.Repository;
using static LMS.Common.CustomError;

namespace LMS.Service
{
    public interface IBorrowService
    {
        Task<IEnumerable<Borrow>> GetAllAsync();
        Task<Borrow> GetByIdAsync(int id);
        Task AddAsync(Borrow obj);
        Task UpdateAsync(int id, Borrow obj);
        Task ReturnBookAsync(int id);
        Task DeleteAsync(int id);
    }
    public class BorrowService : IBorrowService
    {
        private readonly IRepository<Borrow> _borrowRepository;
        private readonly IRepository<Book> _bookRepository;

        public BorrowService(IRepository<Borrow> borrowRepository, IRepository<Book> bookRepository)
        {
            _borrowRepository = borrowRepository;
            _bookRepository = bookRepository;
        }
        public async Task<IEnumerable<Borrow>> GetAllAsync()
        {
            try
            {
                var list = await _borrowRepository.GetAllAsync();

                if (list == null || !list.Any())
                    throw new AppCustomException("No borrows found.");

                return list;
            }
            catch (AppCustomException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to retrieve borrow list: ", ex);
            }
        }
        public async Task<Borrow> GetByIdAsync(int id)
        {
            try
            {
                var borrow = await _borrowRepository.GetByIdAsync(id);

                if (borrow == null)
                    throw new KeyNotFoundException($"Borrow with ID {id} not found.");

                return borrow;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to retrieve borrow: ", ex);
            }
        }
        public async Task AddAsync(Borrow obj)
        {
            try
            {
                // 2000ms delay
                await Task.Delay(2000);

                obj.BorrowDate = DateTime.Now;
                obj.DueDate = DateTime.Now.AddDays(7);

                // Check max 5 active borrows for the member
                var activeBorrowCount = (await _borrowRepository.GetAllAsync())
                    .Count(b => b.MemberId == obj.MemberId);

                if (activeBorrowCount >= 5)
                    throw new AppCustomException("Member has reached the maximum of 5 active borrowings.");


                var book = await _bookRepository.GetByIdAsync(obj.BookId);

                if (book == null)
                    throw new KeyNotFoundException($"Book with ID {obj.BookId} not found.");

                if (book.CopiesAvailable <= 0)
                    throw new AppCustomException($"Book '{book.Title}' is not available.");

                book.CopiesAvailable--;   // reduce copies
                if (book.CopiesAvailable == 0)
                {
                    book.Status = false;
                }

                await _bookRepository.UpdateAsync(book);

                await _borrowRepository.AddAsync(obj);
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
                throw new Exception("An error occurred while creating the borrow", ex);
            }
        }

        public async Task UpdateAsync(int id, Borrow model)
        {
            try
            {
                var obj = await _borrowRepository.GetByIdAsync(id);

                if (obj == null)
                    throw new KeyNotFoundException($"Borrow with ID {id} not found.");

                // Update properties
                obj.BorrowDate = model.BorrowDate;
                obj.DueDate = model.DueDate;
                obj.ReturnDate = model.ReturnDate;

                await _borrowRepository.UpdateAsync(obj);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while updating the borrow.", ex);
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var obj = await _borrowRepository.GetByIdAsync(id);

                if (obj == null)
                    throw new KeyNotFoundException($"Borrow with ID {id} not found.");

                await _borrowRepository.DeleteAsync(id);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while deleting the borrow: ", ex);
            }
        }
        public async Task ReturnBookAsync(int id)
        {
            try
            {
                var obj = await _borrowRepository.GetByIdAsync(id);

                if (obj == null)
                    throw new KeyNotFoundException($"Borrow with ID {id} not found.");

                var book = await _bookRepository.GetByIdAsync(obj.BookId);
                
                if (book != null)
                {
                    book.CopiesAvailable++;   // increase copies

                    if (book.CopiesAvailable == 0)
                        book.Status = false;

                    await _bookRepository.UpdateAsync(book);
                }

                await _borrowRepository.DeleteAsync(id);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while deleting the borrow: ", ex);
            }
        }

    }
}
