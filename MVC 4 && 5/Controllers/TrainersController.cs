using GymManagement.BLL.Service.Interface;
using GymManagement.BLL.ViewModel;
using GymManagement.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace MVC_4____5.Controllers
{
    [Authorize(Roles = "SuperAdmin")] // مسمحله انه يدخل 
    public class TrainersController : Controller
    {       // 1
            // // Connection DataBase :: TrainerSrevice

        private readonly ITrainerService _trainerService;
        public TrainersController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }
        //------------------------------------------------------------

        #region Get 

        // Get :: BaseURL / Trainers /Index => List All Trainer 
        public async Task<IActionResult> Index(CancellationToken ct )
        {
            var trainers = await _trainerService.GetAllAsync(ct);
            return View(trainers);
        }

        // Get :: BaseURl / Trainers / Details {id} =>  Get Specific Trainer  

        public async Task<IActionResult>Details(int id, CancellationToken ct) 
        {
            var trainer = await _trainerService.GetTrainerDetailsByIdAsync(id, ct);

            if (trainer == null)
            {
                return NotFound();
            }

            return View(trainer);
        }

        #endregion

        #region  Create 

        // Get :: BaseURL /Trainers / Create => show Empty Form :
        [HttpGet]
        public IActionResult Create()
            => View();


        //  اللي هيبعت للداتا بيز 
        // Post  :: BaseURL / Trainers / Create {Trainer} => SubMit Form 

        [HttpPost]
        public async Task <IActionResult>CreateTrainer(CreateTrainerViewModel model ,CancellationToken ct)
        {
            //Check 
            if (!ModelState.IsValid) return View(nameof(Create), model);

            var result = await _trainerService.CreateTrainerAysnc(model, ct);

            return RedirectToAction(nameof(Index));


        }

        #endregion

        #region Edit 
        //Get :: BaseURL / Trainers /Edit /{id} => Show Edit Form 
        [HttpGet]
        public  async Task <IActionResult> Edit(int id , CancellationToken ct )
        {
            var trainer = await _trainerService.GetTrainerToUpdateAsync(id, ct);

            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
              
        }

        //  اللي هيبعت للداتا بيز 
        //Post :: BaseURL /Trainers / Edit {trainers } => Submit Form 

        [HttpPost]
        public async Task<IActionResult>Edit([FromRoute] int id , TrainerToUpateViewModel model , CancellationToken ct)
        {
            //Check Model State
            if (!ModelState.IsValid) return View(model);

            var result = await _trainerService.UpdateTrainerAysnc(id, model, ct);

            if (result.success)//True
                TempData["SuccessMessage"] = "TrainerUpdateSuccessfully";
            else
                TempData["ErrorMessage"] = "Failed To Update Trainer";

            return RedirectToAction(nameof(Index));

        }


        #endregion

        #region Delete
        //Get :: BaseURL / Trainers / Delete {id }=> Show Validation Page 
        public async Task<IActionResult>Delete(int id , CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailsByIdAsync(id, ct);
            if(trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";

                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }


        //////

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>DeleteConfirmed([FromRoute]int id , CancellationToken ct)
        {
            var result = await _trainerService.DeleteTrainerAsync(id, ct);

            if (result.success)//True // Delete Trainer :

                TempData["SuccessMessage"] = "Trainer Delete Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Delete Trainer";

            return RedirectToAction(nameof(Index));

        }


        #endregion



    }
}
