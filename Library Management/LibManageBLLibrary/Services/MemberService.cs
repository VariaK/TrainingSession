using LibManageBLLibrary.Interfaces;
using LibManageDALLibrary.Interfaces;
using LibManageDALLibrary.Repositories;
using LibManageModelLibrary.Models;

namespace LibManageBLLibrary.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService()
        {
            _memberRepository = new MemberRepository();
        }

        public Member AddMember(Member member)
        {
            return _memberRepository.AddMember(member);
        }

        public Member UpdateMember(Member member)
        {
            return _memberRepository.UpdateMember(member);
        }

        public Member DeleteMember(int memberId)
        {
            return _memberRepository.DeleteMember(memberId);
        }

        public Member GetMemberById(int memberId)
        {
            return _memberRepository.GetMemberById(memberId);
        }

        public Member SearchByPhone(string phone)
        {
            return _memberRepository.GetMemberByPhone(phone);
        }

        public Member SearchByEmail(string email)
        {
            return _memberRepository.GetMemberByEmail(email);
        }

        public ICollection<Member> GetAllMembers()
        {
            return _memberRepository.GetAllMembers();
        }

        public ICollection<Member> GetInactiveMembers()
        {
            return _memberRepository.GetInactiveMembers();
        }

        public bool UpdateMembershipStatus(int memberId, bool isActive)
        {
            var member = _memberRepository.GetMemberById(memberId);
            if (member == null)
                return false;

            member.IsActive = isActive;
            _memberRepository.UpdateMember(member);
            return true;
        }

        public bool DeactivateMember(int memberId)
        {
            return UpdateMembershipStatus(memberId, false);
        }
    }
}