using LMS.Model;
using LMS.Repository;
using LMS.ViewModel;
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
        Task<SummaryBorrow> SummaryBorrows(DateTime startDate, DateTime endDate);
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
                obj.ReturnDate = null;

                // Check max 5 active borrows for the member
                var activeBorrowCount = (await _borrowRepository.GetAllAsync())
                    .Count(b => b.MemberId == obj.MemberId && b.ReturnDate == null);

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
                
                if(obj.ReturnDate != null)
                {
                    throw new KeyNotFoundException($"Borrow with ID {id} already returned.");
                }

                var book = await _bookRepository.GetByIdAsync(obj.BookId);
                
                if (book != null)
                {
                    book.CopiesAvailable++;   // increase copies

                    if (book.CopiesAvailable >= 1 && book.Status == false)
                        book.Status = true;

                    await _bookRepository.UpdateAsync(book);
                }

                obj.ReturnDate = DateTime.Now;
                await _borrowRepository.UpdateAsync(obj);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while returning the borrow: ", ex);
            }
        }
        public async Task<SummaryBorrow> SummaryBorrows(DateTime startDate, DateTime endDate)
        {
            try
            {
                var borrows = (await _borrowRepository.GetAllAsync())
                .Where(b => b.BorrowDate.Date >= startDate.Date && b.BorrowDate.Date <= endDate.Date)
                .ToList();

                int totalBorrow = borrows.Count();

                var totalReturn = borrows.Count(b => b.ReturnDate != null);

                var totalActiveRecord = borrows.Count(b => b.ReturnDate == null);

                var mostBorrowed = borrows
                    .GroupBy(b => b.BookId)
                    .Select(g => new { BookId = g.Key, Count = g.Count() })
                    .OrderByDescending(g => g.Count)
                    .FirstOrDefault();

                string mostBorrowedBookTitle = "";
                int mostBorrowedCount = 0;

                if (mostBorrowed != null)
                {
                    var book = await _bookRepository.GetByIdAsync(mostBorrowed.BookId);

                    if (book != null)
                        mostBorrowedBookTitle = book.Title;
                    mostBorrowedCount = mostBorrowed.Count;
                }

                return new SummaryBorrow
                {
                    TotalBorrow = totalBorrow,
                    TotalReturn = totalReturn,
                    TotalActiveBorrow = totalActiveRecord,
                    MostBorrowedBook = mostBorrowedBookTitle,
                    MostBorrowedCount = mostBorrowedCount
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to retrieve Summary: ", ex);
            }
            
        }

    }
}
