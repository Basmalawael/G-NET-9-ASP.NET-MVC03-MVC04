using AutoMapper;
using GymManagement.BLL.Service.Interface;
using GymManagement.BLL.ViewModel;
using GymManagement.BLL.ViewModel.Common;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repository.Interface;
using MVC1.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Service.Class
{
  
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;
        //Conection 
        public MemberService(IUnitOfWork unitOfWork , IMapper mapper ,IAttachmentService attachmentService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _attachmentService = attachmentService;
        }


        public async Task<Result> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var EmailEx = await _unitOfWork.GetRepository<Member>().AnyAysnc(X => X.Email == model.Email);

            if (EmailEx) { return Result.Validation("This email address is already registered."); }

            var PhoneEx = await _unitOfWork.GetRepository<Member>().AnyAysnc(X => X.Phone == model.Phone);

           if (PhoneEx) { return Result.Validation("This phone number is already in use by another member."); }

            //Upload Photo :
            var storedPhotoName = await _attachmentService.UploadAysnc(model.ProfilePhoto.OpenReadStream(),model.ProfilePhoto.FileName, "MembersPhoto");
            if (string.IsNullOrWhiteSpace(storedPhotoName)) return Result.Validation("Not Found");

            // Add Table Member 

            //CreateMemberViewModel => Member 

            var member = _mapper.Map<Member>(model);
            member.ProfilePhoto = storedPhotoName;
         
            _unitOfWork.GetRepository<Member>().AddAsync(member); // Repo ,,, Add

            var result = await _unitOfWork.SaveChangesAsync(ct);   // Unit of Work .. Save 

            if( result > 0 )
            {
               return Result.OK(); 
            }
          _attachmentService.Delete(storedPhotoName, "MemberPhoto"); 
           return Result.Fail("Failed To Create Member"); //True 

        }


        public async Task<Result> DeleteMemberAsync(int memberId)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberId);

            if (member is null) return Result.Validation("Member Not Found");


            var HasActiveBooking = await _unitOfWork.GetRepository<Booking>()

                    .AnyAysnc(B => B.MemberId == memberId && B.Session != null && B.Session.StartDate > DateTime.Now);

            if (HasActiveBooking)
            {
                return Result.Validation("Cannot delete member because they have an active session booking.");
            }

            _unitOfWork.GetRepository<Member>().DeleteAsync(member);

             await _unitOfWork.SaveChangesAsync();

            return Result.OK();
        }

    

        public async Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync(ct :ct);

            if (!members.Any()) return [];

            //member => View Model 
            List<MemberViewModel> memberVM = new List<MemberViewModel>();

            foreach (var member in members)
            {
                var memberViewModel = _mapper.Map<Member, MemberViewModel>(member);

                memberVM.Add(memberViewModel);
            }
            return memberVM;

        }

        public async Task<MemberViewModel?> GetMemberDetailsByIdAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);

            if (member == null) return  null;

            //Table = Member
            //Return = Member view Model 

            var model = _mapper.Map<Member, MemberViewModel>(member);

            //Check 
            var ActiveMembership = await _unitOfWork.GetRepository<MemberShip>().FirstOrDefaultAsync(X => X.MemberId == memberId && X.EndDate > DateTime.Now);
            if (ActiveMembership is not null)
            {
                var ActivePlan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(ActiveMembership.PlanId , ct);
                model.PlanName            = ActivePlan?.Name;
                model.MembershipStartDate = ActiveMembership.CreatedAt.ToString();
                model.MembershipEndDate  = ActiveMembership.EndDate.ToString();

            }
            return model;   
        }

        public async Task<HealthRecordViewModel> GetMemberHealthRecord(int memberId, CancellationToken ct)
        {
            // Data Base 1 // 2 Re
            var record = await _unitOfWork.GetRepository<HealthRecord>().FirstOrDefaultAsync(X => X.MemberId == memberId, ct : ct); 

            if (record is null) return null; 

            return _mapper.Map<HealthRecord, HealthRecordViewModel>(record);
  

        }

        public async Task<MemberToUpdateViewModel> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member is null) return null;

            else
                return _mapper.Map<Member , MemberToUpdateViewModel>(member);
        }

        public async Task<Result> UpdateMemberAsync(int id, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
        
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(id, ct);


            var EmailEx = await _unitOfWork.GetRepository<Member>().AnyAysnc(X => X.Email == model.Email && X.Id != id, ct);

            if (EmailEx) { return Result.Validation("This email address is already registered."); }

            var PhoneEx = await _unitOfWork.GetRepository<Member>().AnyAysnc(X => X.Phone == model.Phone && X.Id != id, ct);

            if (PhoneEx) { return Result.Validation("This phone number is already in use by another member."); }


            _mapper.Map (model ,member);
            member.UpdatedAt = DateTime.Now;

      

            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0 ? Result.OK() : Result.Fail("Failed To UpdateMember");
        }

    }
}
