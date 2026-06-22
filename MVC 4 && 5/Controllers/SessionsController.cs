using GymManagement.BLL.Service.Interface;
using GymManagement.BLL.ViewModel;
using GymManagement.BLL.ViewModel.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace MVC_4____5.Controllers
{
    public class SessionsController : Controller
    {
        #region Conection :

        private readonly ISessionService _sessionService;
        //Conection 
        public SessionsController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }
        #endregion

        #region Get :
        //Get :: Base URL /Sessions / Index 

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await _sessionService.GetAllSessionAsync(ct);
            return View(sessions);
        }

        //Get :: Base URL / Session / Details /{Id}:

        public async Task<IActionResult> Details(int id , CancellationToken ct)
        {
            // controller ... Services 
            var result = await _sessionService.GetSessionByIdAsync(id ,ct);

            if (result.success) return View(result.value);

            else
            {
                TempData["ErrorMessage"] = result.error;

                return RedirectToAction(nameof(Index));
            }

        }


        #endregion

        #region Create :

        [HttpGet]
        public  async Task<IActionResult> Create()
        {
            await DropDown(); //الاول 

            return View();
        }

        // Post 
        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
         // Check Model State
         if (!ModelState.IsValid)
            {
              await DropDown(); // فشل 

                return View(model);
            }
            var result = await _sessionService.CreateSessionAsync(model, ct);

            if (result.success)
            {
                TempData["SuccessMessage"] = "Session Created ";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = result.error;

            await DropDown(); 

            return View(model);

        } 
        private async Task DropDown()
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainerDropDown(), "Id", "Name");
            ViewBag.Categories = new SelectList(await _sessionService.GetCategoryDropDown(), "Id", "CategoryName");
        }


        #endregion

        #region Update :
        [HttpGet]
        public async Task <IActionResult> Edit (int Id , CancellationToken ct = default)
        {
            var result = await _sessionService.GetSessionToUpdate(Id, ct);

            if (result.success)
            {
                await GetTrainerList();

                return View(result.value);
            }

            else
            {
                TempData["ErrorMessage"] = result.error;

             

                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int Id , UpdateSessionViewModel model , CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
               await GetTrainerList();

                return View(model);
            }
            var result = await _sessionService.UpdateSessionAsync(Id, model, ct);

            if (result.success)
            {
                TempData["SuccessMessage"] = " Session Updated ";

            

                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = result.error;

                await GetTrainerList();

                return View(model);
            }

        }


      private async Task GetTrainerList()
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainerDropDown(), "Id", "Name");
        }



        #endregion

        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete (int id , CancellationToken ct)
        {
            var result = await _sessionService.GetSessionByIdAsync(id ,ct);
            if (result.success)
            {
                return View(result.value);
            }
            else
            {
                TempData["ErrorMessage"] = result.error;
                return RedirectToAction(nameof(Index));
            }

        }


        [HttpPost]

        public async Task<IActionResult> DeleteConfirmed(int id ,CancellationToken ct)
        {
            var result = await _sessionService.DeleteSessionAsync(id);

            TempData[result.success ? "SuccessMessage" : "ErrorMessage"]
                = result.success ? "SuccesDeleted" : result.error;


            return RedirectToAction(nameof(Index));
        }


        #endregion


    }
}
