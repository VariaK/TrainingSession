using LibraryManagement.Contexts;
using LibraryManagement.Models;

namespace LibraryManagement.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly LibraryDbContext _context;

        public MemberRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public Member AddMember(Member member)
        {
            _context.Members.Add(member);

            _context.SaveChanges();

            return member;
        }

        public ICollection<Member> GetAllMembers()
        {
            return _context.Members.ToList();
        }

        public Member? GetMemberById(int id)
        {
            return _context.Members
                .FirstOrDefault(m => m.MemberId == id);
        }
    }
}