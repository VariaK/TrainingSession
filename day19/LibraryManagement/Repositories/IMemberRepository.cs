using LibraryManagement.Models;

namespace LibraryManagement.Repositories
{
    public interface IMemberRepository
    {
        Member AddMember(Member member);

        ICollection<Member> GetAllMembers();

        Member? GetMemberById(int id);
    }
}