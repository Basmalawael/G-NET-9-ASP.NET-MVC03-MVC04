using GymManagement.BLL.Service.Class;
using GymManagement.BLL.Service.Interface;
using GymManagement.BLL.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace MVC_4____5.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMembershipService _membershipService;

        // Service :
        public MemberShipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        #region Get All Member


        public IActionResult Index()
        {
            var membership = _membershipService.GetAllMemberShips();
            return View(membership);
        }

        #endregion

        #region Create
        //Get :: BaseURL /MemberShip /Create => Show Empty Form :
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await DropDown();
            return View();
        }
            

        //Post :: BaseURL /MemberShip /Create /{MemberShip}  => Submit Form 
        //Create MemberShip :

        [HttpPost]

        public async Task<IActionResult> Create(CreateMemberShipViewModel model)
        {

            if (!ModelState.IsValid)
            {
                await DropDown();

                return View(model);
            }

            var result = await _membershipService.CreateMemberShipAsync(model);

            if (result.success)
            {
                TempData["SuccessMessage"] = "MemberShip Created ";

                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = result.error;

            await DropDown();

            return View(model);

        }


        #endregion

        #region Cancel

        [HttpPost]
     
        public async Task<IActionResult>Cancel(int id)
        {
            var result = await _membershipService.CancelMemberShipAsync(id);

            if (result.success)
                TempData["SuccessMessage"] = "MemberShip Deleted Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Delete MemberShip";
            return RedirectToAction(nameof(Index));
        }

        #endregion








        private async Task DropDown()
        {
            ViewBag.Plans = new SelectList(await _membershipService.GetPlanDropDown(), "Id", "PlanName");
            ViewBag.Members = new SelectList(await _membershipService.GetMemberDropDown(), "Id", "MemberName");
        }


    }

    } 

