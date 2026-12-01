using AutoMapper;
using GymManagement.BLL.Service.Class;
using GymManagement.BLL.Service.Interface;
using GymManagement.BLL.ViewModel;
using GymManagement.BLL.ViewModel.Common;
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
        private readonly IMapper _mapper;

        public PlansController(IPlanServices planServices, IGenericRepository<Plan> planRepo , IMapper mapper)
        {
            _planServices = planServices;
            _planRepo = planRepo;
            _mapper = mapper;
        }

        // Get :: URL /Plans/Index 
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepo.GetAllAsync(ct: ct);
            var planViewModels = _mapper.Map<IEnumerable<PlanViewModel>>(plans);
            return View(planViewModels);
        }

        // Get :: URL /Plans/Details/{id}
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);

            if (plan == null)
                return RedirectToAction(nameof(Index));

            var planViewModel = _mapper.Map<PlanViewModel>(plan);

          
            return View(planViewModel);
        }

        #region Edit :

        // Get :: URL /Plans/Edit/{id}
     
        [HttpGet]
        [Route("/Plans/Edit/{id}")]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var result = await _planServices.GetPlanToUpdateAsync(id, ct);
            if (result == null || !result.success)
            {
                TempData["ErrorMessage"] = "Plan Not Found !";
                return RedirectToAction(nameof(Index));
            }
            var viewModel = result.value;

            return View(viewModel);
          
        } //

        // Post :: URL /Plans/Edit/{id}
    
        [HttpPost]
        [Route("/Plans/Edit/{id}")] // 
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PlanToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _planServices.UpdatePlanAysnc(id, model, ct);

            if (result.success)
                TempData["SuccessMessage"] = "Plan Updated Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Update Plan (Plan might have active memberships)";

            return RedirectToAction(nameof(Index));
        }

        #endregion
        [HttpPost]
        public async Task<IActionResult>Activate (int id , CancellationToken ct )
        {
            var result = await _planServices.TogglePlanStatusAsync(id, ct);
            if (result.success)
            {
                TempData["SuccessMessage"] = "Plan Status Changed";
            }
            else
                TempData["ErrorMessage"] = "Failed To Toggle Plan Status";

            return RedirectToAction(nameof(Index));
        }
 


    }
}



        
    
