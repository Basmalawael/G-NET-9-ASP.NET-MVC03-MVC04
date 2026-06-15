using GymManagement.BLL.Service.Interface;
using GymManagement.BLL.ViewModel;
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

        //Conection DataBase 
        public PlanServices(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public async Task<PlanToUpdateViewModel> GetPlanToUpdateAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(planId, ct);

            if (plan is null) return null;
            else
                return new PlanToUpdateViewModel()
                {
                    Id = plan.Id,
                    Name = plan.Name,
                    DurationDays = plan.DurationDays,
                    Description = plan.Description,
                    Price = plan.Price
                };


        }

        public async Task<string> TogglePlanStatusAsync(int id, CancellationToken ct = default)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(id, ct);

            if (plan is null) return "Not Found";

            //Check

            if (plan.IsActive)
            {
                var hasMembership = await _unitOfWork.GetRepository<MemberShip>()
                    .AnyAysnc(p => p.Id == id && p.EndDate > DateTime.Now, ct);

                if (hasMembership) { return "HasActiveMemberships"; }   //No Delete

                plan.IsActive = false;

            }
            else
            {
                
                plan.IsActive = true;
            }
            plan.UpdatedAt = DateTime.Now;

            await _unitOfWork.SaveChangesAsync(ct);

            return "Success";

        }

        public async Task<bool> UpdatePlanAysnc(int id, PlanToUpdateViewModel model, CancellationToken ct = default)
        {
           

            var hasActiveMemberships = await _unitOfWork.GetRepository<MemberShip>().AnyAysnc(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            // 2. لو لقانا أي مشترك لسه عقده ساري ومخلصش
            if (hasActiveMemberships)
            {
                // اقطع العملية فوراً وارجع false، والكنترولر هيطلع ميسدج ترفض الحفظ لحماية عقودهم
                return false;
            }

            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(id, ct);
            if (plan is null) return false;

            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.Description = model.Description;
        
            plan.UpdatedAt = DateTime.Now;

            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0;
        }


        #endregion
    }
}
