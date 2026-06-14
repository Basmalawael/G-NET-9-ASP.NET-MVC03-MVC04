using GymManagement.DAL.Repository.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC1.Context;
using MVC1.Models;
using System.Threading.Tasks;

namespace MVC1.Controllers
{
    [Route("Plans/[action]")]
    public class PlansController : Controller 
    {
        private readonly  IGenericRepository<Plan>   _planRepos;
        public PlansController(IGenericRepository<Plan> planRepository)
        {
            _planRepos = planRepository;
        }



        //Get :: URL / Plan / Index 

        public async Task<IActionResult> Index(CancellationToken ct )
        {
            var plans = await _planRepos.GetAllAsync(ct: ct);
            return View(plans);
        }

        // Get :: URL /Plan / Details / {id}
        public async Task<IActionResult> Details(int id , CancellationToken ct)
        {
            var plan = await _planRepos.GetByIdAsync(id, ct); 
            
            if (plan == null)
                return  RedirectToAction(nameof(Index));
              
            return View(plan);
        }


    }
}
