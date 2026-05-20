using LibraryManagement.Models;
using LibraryManagement.Repositories;

namespace LibraryManagement.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _repository;

        public MemberService(IMemberRepository repository)
        {
            _repository = repository;
        }

        public Member AddMember(Member member)
        {
            if (string.IsNullOrWhiteSpace(member.Member_Name))
                throw new Exception("Name cannot be empty");

            if (string.IsNullOrWhiteSpace(member.Member_Email))
                throw new Exception("Email cannot be empty");

            if (string.IsNullOrWhiteSpace(member.Member_Phone))
                throw new Exception("Phone number cannot be empty");

            return _repository.AddMember(member);
        }

        public ICollection<Member> GetAllMembers()
        {
            return _repository.GetAllMembers();
        }

        public Member? GetMemberById(int id)
        {
            return _repository.GetMemberById(id);
        }
    }
}