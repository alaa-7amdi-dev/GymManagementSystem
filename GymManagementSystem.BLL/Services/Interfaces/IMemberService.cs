using GymManagementSystem.BLL.Services.ViewModels.MemberViewModels;
using GymManagementSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken cn=default);
        Task<bool> CreateMemberAsync(CreateMemberViewModel create ,CancellationToken cn);
        Task<MemberViewModel?> GetDetailsByIdAsync(int id ,CancellationToken  cn =default);
        Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int memberId,CancellationToken cn = default);
        Task<MemberToUpdateViewModel?> GetMemberToUpdetaAsync(int memberId , CancellationToken cn);
        Task<bool> UpdateMember(int memberId,MemberToUpdateViewModel model ,CancellationToken cn=default);
        Task<bool> DeleteMemberAysnc(int memberId, CancellationToken cn=default);
    }

}
