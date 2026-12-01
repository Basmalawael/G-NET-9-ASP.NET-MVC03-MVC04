using AutoMapper;
using GymManagement.BLL.Service.Interface;
using GymManagement.BLL.ViewModel;
using GymManagement.BLL.ViewModel.Common;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repository.Classes;
using GymManagement.DAL.Repository.Interface;
using MVC1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Service.Class
{
    public class PlanServices : IPlanServices
    {
        #region Connection DataBase :: 

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;


        //Conection DataBase 
        public PlanServices(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<PlanViewModel>>> GetAllPlanAsync(CancellationToken ct = default)
        {
         
            var plans = await _unitOfWork.GetRepository<Plan>().GetAllAsync(ct: ct);

      
            var result = _mapper.Map<List<PlanViewModel>>(plans);

       
            return Result<IEnumerable<PlanViewModel>>.OK(result);
        }

        public async Task<Result<PlanViewModel>> GetByIdAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(planId, ct);
            if (plan is null) return Result<PlanViewModel>.NotFound();

             var result = _mapper.Map<Plan, PlanViewModel>(plan);

             return Result<PlanViewModel>.OK(result);
            
        }

        // Mapper Plan ... PlanToUpdateViewModel
        public async Task<Result<PlanToUpdateViewModel>> GetPlanToUpdateAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(planId, ct);

            if (plan is null) return null;

           var result = _mapper.Map<Plan ,  PlanToUpdateViewModel>(plan);

            return Result<PlanToUpdateViewModel>.OK(result);

        }



        public async Task<Result> TogglePlanStatusAsync(int id, CancellationToken ct = default)
        {
            // 1. جلب الخطة من قاعدة البيانات
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(id, ct);

            if (plan is null) return Result.NotFound("Plan Not Found");


            var hasActiveMemberships = await _unitOfWork.GetRepository<MemberShip>().AnyAysnc(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            // 2. التحقق من العضويات النشطة قبل الإيقاف
            if (plan.IsActive && hasActiveMemberships)
            {
                return Result.Fail("Cannot deactivate a plan with active memberships.");
            }
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

              _unitOfWork.GetRepository<Plan>().UpdateAsync(plan);
            await _unitOfWork.SaveChangesAsync();

            return Result.OK();



        }


        public async Task<Result> UpdatePlanAysnc(int id, PlanToUpdateViewModel model, CancellationToken ct = default)
        {
           

            var hasActiveMemberships = await _unitOfWork.GetRepository<MemberShip>().AnyAysnc(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            // 2. لو لقانا أي مشترك لسه عقده ساري ومخلصش
            if (hasActiveMemberships)
            {
                // اقطع العملية فوراً وارجع false، والكنترولر هيطلع ميسدج ترفض الحفظ لحماية عقودهم
                return Result.Validation("Cannot update this plan because there are members with active memberships linked to it.");
            }

            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(id, ct);
            if (plan is null) return Result.Validation("Plan Not Found");

            _mapper.Map(model , plan) ;
        
            plan.UpdatedAt = DateTime.Now;

            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0 ? Result.OK() : Result.Fail("Failed To Update Plan");
        }

        #endregion
    }
}
