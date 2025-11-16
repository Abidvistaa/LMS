using LMS.Model;
using LMS.Repository;

namespace LMS.Service
{
    public interface IMemberService
    {
        Task<IEnumerable<Member>> GetAllAsync();
        Task<Member> GetByIdAsync(int id);
        Task AddAsync(Member obj);
        Task UpdateAsync(Member obj);
        Task DeleteAsync(int id);
    }
    public class MemberService : IMemberService
    {
        private readonly IRepository<Member> _repository;

        public MemberService(IRepository<Member> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<Member>> GetAllAsync() => _repository.GetAllAsync();
        public Task<Member> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(Member obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(Member obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
