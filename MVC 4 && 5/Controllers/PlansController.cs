using GymManagement.BLL.Service.Class;
using GymManagement.BLL.Service.Interface;
using GymManagement.BLL.ViewModel;
using GymManagement.DAL.Repository.Classes;
using GymManagement.DAL.Repository.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC1.Context;
using MVC1.Models;
using System.Threading.Tasks;

namespace MVC_4____5.Controllers
{
    [Route("Plans/[action]")]
    public class PlansController : Controller
    {
        private readonly IPlanServices _planServices;
        private readonly IGenericRepository<Plan> _planRepo;

        public PlansController(IPlanServices planServices, IGenericRepository<Plan> planRepo)
        {
            _planServices = planServices;
            _planRepo = planRepo;
        }

        // Get :: URL /Plans/Index 
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepo.GetAllAsync(ct: ct);
            return View(plans);
        }

        // Get :: URL /Plans/Details/{id}
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);

            if (plan == null)
                return RedirectToAction(nameof(Index));

            return View(plan);
        }

        #region Edit :

        // Get :: URL /Plans/Edit/{id}
        [HttpGet]
        [HttpGet]
        [Route("/Plans/Edit/{id}")]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planServices.GetPlanToUpdateAsync(id, ct);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan Not Found !";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        } //

        // Post :: URL /Plans/Edit/{id}
        [HttpPost]
        [HttpPost]
        [Route("/Plans/Edit/{id}")] // 
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PlanToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _planServices.UpdatePlanAysnc(id, model, ct);

            if (result)
                TempData["SuccessMessage"] = "Plan Updated Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Update Plan (Plan might have active memberships)";

            return RedirectToAction(nameof(Index));
        }

        #endregion



        #region Botton
        [HttpPost]

        public async Task <IActionResult> ToggleStatus(int id , CancellationToken ct)
        {
            var result = await _planServices.TogglePlanStatusAsync(id ,ct);
            if(result == "Success")
            {
                TempData["SuccessMessage"] = "Plan Status Changed";
            }

            else if (result == "HasActiveMemberships")
            {
                TempData["ErrorMessage"] = "Cannot deactivate a plan with active memberships.";
            }
            else
            {
                TempData["ErrorMessage"] = "Plan not found.";
            }

            return RedirectToAction(nameof(Index));
        }
           


        #endregion



    }
}



        
    
