using GymSystemDemo.Repositories.Interfaces;
using GymSystemDemo.Services.Interfaces;
using GymSystemDemo.ViewModels.Member;

namespace GymSystemDemo.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;

        // Inject MemberRepository From The Container
        public MemberService(IMemberRepository memberRepo)
        {
            this.memberRepo = memberRepo;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);

            // Member -> MemberViewModel
            var memberVM = members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });
            return memberVM;
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
            if (member == null)
                return null;

            // Member -> MemberDetailsViewModel
           var memberVM = new MemberDetailsViewModel()
           {
               Id = member.Id,
               Name = member.Name,
               Email = member.Email,
               Phone = member.Phone,
               Gender = member.Gender.ToString(),
               DateOfBirth = member.DateOfBirth.ToString("yyyy-MM-dd"),
               Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.Country}"
           };
            return memberVM;
        }
    }
}
