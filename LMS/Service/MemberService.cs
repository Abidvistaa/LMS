using LMS.Model;
using LMS.Repository;
using Microsoft.EntityFrameworkCore;
using static LMS.Common.CustomError;

namespace LMS.Service
{
    public interface IMemberService
    {
        Task<IEnumerable<Member>> GetAllAsync();
        Task<Member> GetByIdAsync(int id);
        Task AddAsync(Member obj);
        Task UpdateAsync(int id, Member obj);
        Task DeleteAsync(int id);
    }
    public class MemberService : IMemberService
    {
        private readonly IRepository<Member> _memberRepository;
        private readonly IRepository<Borrow> _borrowRepository;

        public MemberService(IRepository<Member> memberRepository, IRepository<Borrow> borrowRepository)
        {
            _memberRepository = memberRepository;
            _borrowRepository = borrowRepository;
        }
        public async Task<IEnumerable<Member>> GetAllAsync()
        {
            try
            {
                var list = await _memberRepository.GetAllAsync();

                if (list == null || !list.Any())
                    throw new AppCustomException("No members found.");

                return list;
            }
            catch (AppCustomException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to retrieve member list: ", ex);
            }
        }
        public async Task<Member> GetByIdAsync(int id)
        {
            try
            {
                var member = await _memberRepository.GetByIdAsync(id);

                if (member == null)
                    throw new KeyNotFoundException($"Member with ID {id} not found.");

                return member;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to retrieve member: ", ex);
            }
        }
        public async Task AddAsync(Member obj)
        {
            try
            {
                var memberExist = (await _memberRepository.GetAllAsync()).Where(m => m.Email == obj.Email).Any();

                if (memberExist)
                    throw new AppCustomException("Email already exists.");
                
                obj.JoinDate = DateTime.Now;

                await _memberRepository.AddAsync(obj);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the member", ex);
            }
        }

        public async Task UpdateAsync(int id, Member model)
        {
            try
            {
                var obj = await _memberRepository.GetByIdAsync(id);

                if (obj == null)
                    throw new KeyNotFoundException($"Member with ID {id} not found.");

                // Update properties
                obj.FullName = model.FullName;
                obj.Email = model.Email;
                obj.Phone = model.Phone;
                obj.JoinDate = model.JoinDate;
                obj.IsActive = model.IsActive;

                await _memberRepository.UpdateAsync(obj);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while updating the member.", ex);
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var obj = await _memberRepository.GetByIdAsync(id);

                if (obj == null)
                    throw new KeyNotFoundException($"Member with ID {id} not found.");

                var checkExistingBookIdInBorrow = (await _borrowRepository.GetAllAsync())
                    .Where(x => x.MemberId == obj.MemberId).Any();

                if (checkExistingBookIdInBorrow)
                    throw new AppCustomException($"You can't delete! Member with ID {id} already created dependency with Borrow.");

                await _memberRepository.DeleteAsync(id);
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
                throw new Exception("An error occurred while deleting the member: ", ex);
            }
        }

    }
}
