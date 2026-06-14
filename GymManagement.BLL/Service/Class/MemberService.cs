using GymManagement.BLL.Service.Interface;
using GymManagement.BLL.ViewModel;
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

        //Conection DataBase 
        public MemberService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var EmailEx = await _unitOfWork.GetRepository<Member>().AnyAysnc(X => X.Email == model.Email);

            var PhoneEx = await _unitOfWork.GetRepository<Member>().AnyAysnc(X => X.Phone == model.Phone);

            if (EmailEx || PhoneEx) return false;

            // Add Table Member 

            var member = new Member()
            {
                Name = model.Name,
                Phone = model.Phone,
                Email = model.Email,
                Gender =model.Gender,
                DateOfBirth = model.DateOfBirth,

                Address = new Address()
                {
                    City = model.City,
                    Street=model.Street,
                    BuldingNumber= model.BuildingNumber
                },

                HealthRecord = new HealthRecord()
                {
                    BloodType = model.HealthRecordViewModel.BloodType,
                    Note      = model.HealthRecordViewModel.Note,
                    Height    = model.HealthRecordViewModel.Height,
                    Weight    = model.HealthRecordViewModel.Weight
                }

            };

           _unitOfWork.GetRepository<Member>().AddAsync(member); // Repo ,,, Add
            var result = await _unitOfWork.SaveChangesAsync();   // Unit of Work .. Save 
            return result > 0; //True 

        }


        public async Task<bool> DeleteMemberAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);

            if (member is null) return false;


           var HasActiveBooking = await _unitOfWork.GetRepository<Booking>().AnyAysnc(B=>B.MemberId == memberId && B.Session.StartDate > DateTime.Now);//Exception  
            if (HasActiveBooking) return false;

            _unitOfWork.GetRepository<Member>().DeleteAsync(member);

            var result = await _unitOfWork.SaveChangesAsync();

            return result > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync(ct :ct);

            if (!members.Any()) return [];

            //member => View Model 
            List<MemberViewModel> memberVM = new List<MemberViewModel>();

            foreach (var member in members)
            {
                var memberViewModel = new MemberViewModel()
                {
                    Name   = member.Name,
                    Email  = member.Email,
                    Phone  = member.Phone,
                    Photo  = member.ProfilePhoto,
                    Id     = member.Id,
                    Gender = member.Gender.ToString()
                };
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
            var model = new MemberViewModel()
            {
                Name = member.Name,
                Phone = member.Phone,
                Email = member.Email,
                Photo = member.ProfilePhoto,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Address = $"{member.Address.BuldingNumber} - { member.Address.Street} - {member.Address.City}"
            };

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
            var record = await _unitOfWork.GetRepository<HealthRecord>().FirstOrDefaultAsync(X => X.MemberId == memberId, ct : ct); 

            if (record is null) return null;

            return new HealthRecordViewModel()
            { 
                Height    = record.Height,
                Weight    = record.Weight,
                BloodType = record.BloodType,
                Note      = record.Note
            };

        }

        public async Task<MemberToUpdateViewModel> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member is null) return null;

            else
                return new MemberToUpdateViewModel()
                {
                    Name  = member.Name,
                    Email = member.Email,
                    Phone = member.Phone,
                    City  = member.Address.City,
                    Street= member.Address.Street,
                    Photo = member.ProfilePhoto,
                    BuildingNumber = member.Address.BuldingNumber
                 
                };
        }

        public async Task<bool> UpdateMemberAsync(int id, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
        
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(id, ct);

         
            if (member == null)
            {
                return false; 
            }

         
            var EmailEx = await _unitOfWork.GetRepository<Member>().AnyAysnc(M => M.Email == model.Email && M.Id != id);
            var PhoneEx = await _unitOfWork.GetRepository<Member>().AnyAysnc(M => M.Phone == model.Phone && M.Id != id);

            if (EmailEx || PhoneEx) return false;

         
            member.Phone = model.Phone;
            member.Email = model.Email;
            member.Name = model.Name; 

        
            if (member.Address == null)
            {
                member.Address = new Address();
            }

            member.Address.BuldingNumber = model.BuildingNumber;
            member.Address.Street = model.Street;
            member.Address.City = model.City;

            member.UpdatedAt = DateTime.Now;

        
             _unitOfWork.GetRepository<Member>().UpdateAsync(member);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0;
        }

     
    
    
    }
}
