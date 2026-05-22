using LibManageModelLibrary.Models;

namespace LibManageBLLibrary.Interfaces
{
    public interface IMemberService
    {
        Member AddMember(Member member);
        Member UpdateMember(Member member);
        Member DeleteMember(int memberId);
        Member GetMemberById(int memberId);
        Member SearchByPhone(string phone);
        Member SearchByEmail(string email);
        ICollection<Member> GetAllMembers();
        ICollection<Member> GetInactiveMembers();
        bool UpdateMembershipStatus(int memberId, bool isActive);
        bool DeactivateMember(int memberId);
    }
}