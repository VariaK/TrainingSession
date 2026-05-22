using LibManageModelLibrary.Models;

namespace LibManageDALLibrary.Interfaces
{
    public interface IMemberRepository
    {
        Member AddMember(Member member);
        Member UpdateMember(Member member);
        Member DeleteMember(int memberId);
        Member GetMemberById(int memberId);
        Member GetMemberByEmail(string email);
        Member GetMemberByPhone(string phone);
        ICollection<Member> GetAllMembers();
        ICollection<Member> GetInactiveMembers();
    }
}