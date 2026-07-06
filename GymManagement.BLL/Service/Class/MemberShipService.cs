using AutoMapper;
using AutoMapper.Execution;
using GymManagement.BLL.Service.Interface;
using GymManagement.BLL.ViewModel;
using GymManagement.BLL.ViewModel.Common;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repository.Interface;
using Microsoft.AspNetCore.Mvc;
using MVC1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Service.Class
{
    public class MemberShipService : IMembershipService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MemberShipService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken ct = default)
        {


            var memberExist = await _unitOfWork.GetRepository<MemberShip>().AnyAysnc(m => m.Id == model.MemberId, ct);
          
            if (!memberExist) return Result.NotFound("Member Not Found");

          
          
            var planExist = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(model.PlanId, ct);

            if (planExist is null) return Result.NotFound("Plan Not Found");

            if (!planExist.IsActive) return Result.Fail("Plan Is Not Active");



            var hasActive = await _unitOfWork.MembershipRepository.AnyAysnc
                             (m=> m.MemberId == model.MemberId && m.EndDate > DateTime.Now , ct);

            if (hasActive) return Result.Fail("Member Already has An Active MemberShip");

            var membership = _mapper.Map<MemberShip>(model);

            membership.EndDate = DateTime.Today.AddMonths(1);

            _unitOfWork.GetRepository<MemberShip>().AddAsync(membership); // Repo ,,, Add

            var result = await _unitOfWork.SaveChangesAsync();   // Unit of Work .. Save 

            if (result > 0)
            {
                return Result.OK();
            }

            return Result.Fail("Failed To Create Member"); //True 
        }

        public IEnumerable<MemberShipViewModel> GetAllMemberShips()
        {
            var memberships = _unitOfWork.MembershipRepository.GetAllMemberShipsWithMembersAndPlans(m => m.EndDate > DateTime.UtcNow);
            //Membership ==MemberShip ViewModel
            var memberShipViewModel = _mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);

            return memberShipViewModel;
        }

        public async Task<IEnumerable<PlanSelectViewModel>> GetPlanDropDown(CancellationToken ct = default)
        {
            var result = await _unitOfWork.GetRepository<Plan>().GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<PlanSelectViewModel>>(result);
        }

        public async Task<IEnumerable<MemberSelectViewModel>> GetMemberDropDown(CancellationToken ct = default)
        {
            var result = await _unitOfWork.GetRepository<DAL.Models.Member>().GetAllAsync(ct: ct);

            return _mapper.Map<IEnumerable<MemberSelectViewModel>>(result);
        }

        public async Task<Result> CancelMemberShipAsync(int membershipId)
        {
            var membership = await _unitOfWork.GetRepository<MemberShip>().GetByIdAsync(membershipId);
            if (membership is null) return Result.Validation("MemberShip Not Found");


           _unitOfWork.GetRepository<MemberShip>().DeleteAsync(membership);

            await _unitOfWork.SaveChangesAsync();

            return Result.OK();
        }
    }
}
