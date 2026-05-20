using LibraryManagement.Models;

namespace LibraryManagement.Services
{
    public interface IMemberService
    {
        Member AddMember(Member member);

        ICollection<Member> GetAllMembers();

        Member? GetMemberById(int id);
    }
}