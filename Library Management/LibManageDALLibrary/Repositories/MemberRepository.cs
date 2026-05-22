using LibManageDALLibrary.Contexts;
using LibManageDALLibrary.Interfaces;
using LibManageModelLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace LibManageDALLibrary.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly LibraryContext _context;

        public MemberRepository()
        {
            _context = new LibraryContext();
        }

        public Member AddMember(Member member)
        {
            _context.Members.Add(member);
            _context.SaveChanges();
            return member;
        }

        public Member UpdateMember(Member member)
        {
            _context.Members.Update(member);
            _context.SaveChanges();
            return member;
        }

        public Member DeleteMember(int memberId)
        {
            var member = GetMemberById(memberId);

            if (member != null)
            {
                _context.Members.Remove(member);
                _context.SaveChanges();
            }

            return member;
        }

        public Member GetMemberById(int memberId)
        {
            return _context.Members
                           .Include(m => m.MembershipType)
                           .FirstOrDefault(m => m.MemberId == memberId);
        }

        public Member GetMemberByEmail(string email)
        {
            return _context.Members
                           .Include(m => m.MembershipType)
                           .FirstOrDefault(m => m.Member_Email == email);
        }

        public Member GetMemberByPhone(string phone)
        {
            return _context.Members
                           .Include(m => m.MembershipType)
                           .FirstOrDefault(m => m.Member_Phone == phone);
        }

        public ICollection<Member> GetAllMembers()
        {
            return _context.Members
                           .Include(m => m.MembershipType)
                           .OrderBy(m => m.MemberId)
                           .ToList();
        }

        public ICollection<Member> GetInactiveMembers()
        {
            return _context.Members
                           .Include(m => m.MembershipType)
                           .Where(m => !m.IsActive)
                           .OrderBy(m => m.MemberId)
                           .ToList();
        }
    }
}