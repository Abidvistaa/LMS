using LMS.Model;
using LMS.Repository;

namespace LMS.Service
{
    public interface IBorrowService
    {
        Task<IEnumerable<Borrow>> GetAllAsync();
        Task<Borrow> GetByIdAsync(int id);
        Task AddAsync(Borrow obj);
        Task UpdateAsync(Borrow obj);
        Task DeleteAsync(int id);
    }
    public class BorrowService : IBorrowService
    {
        private readonly IRepository<Borrow> _repository;

        public BorrowService(IRepository<Borrow> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<Borrow>> GetAllAsync() => _repository.GetAllAsync();
        public Task<Borrow> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(Borrow obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(Borrow obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
