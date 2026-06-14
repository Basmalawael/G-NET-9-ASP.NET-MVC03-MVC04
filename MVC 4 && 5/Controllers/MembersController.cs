using GymManagement.BLL.Service.Interface;
using GymManagement.BLL.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GymManagement.PL.Controllers
{
    [Route("Members/[action]")]
    public class MembersController : Controller
    {
        //Member Service :
        private readonly IMemberService _memberService;
        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }


        #region Get Member :

        //Get :: BaseURL /Members / Index => List All Members:

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllAsync(ct);
            return View(members);
        }

        //Get :: BaseURL /Members / Details/ {id} => Get Specific Member:

        public async Task<IActionResult> MemberDetails(int Id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsByIdAsync(Id, ct);

            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found !!";
            }
            return View(member);
        }




        //Get :: BaseURL /Members /HealthyRecordDetails/ {id} =>Get Date of  Specific Member With HealthRecord :
        public async Task<IActionResult> HealthRecordDetails(int Id, CancellationToken ct)
        {
            var record = await _memberService.GetMemberHealthRecord(Id, ct);
            if (record is null)
            {
                TempData["ErrorMessage"] = "HealthRecord Not Found !";
                return RedirectToAction(nameof(Index));


            }
            return View(record);

        }


        #endregion

        #region Create :
        //Get :: BaseURL /Members /Create => Show Empty Form 
        [HttpGet]
        public IActionResult Create()
            => View();


        //Post :: BaseURL /Members /Create /{Member}  => Submit Form 
        //Create Member :

        [HttpPost]
        public async Task<IActionResult> CreateMember(CreateMemberViewModel model, CancellationToken ct)
        {
            //Check ModelStats
            if (!ModelState.IsValid) return View(nameof(CreateMember), model); // Error 

            var result = await _memberService.CreateMemberAsync(model, ct); //True 

            if (result)
                TempData["SuccessMessage"] = "Member Create Successflly";
            else
                TempData["ErrorMessage"] = "Member Failed Create";

            return RedirectToAction(nameof(Index));  //All Members 
        }

        #endregion

        #region Edit :
        //Get :: BaseURL / Members /Edit /{id} => Show Edit Form
        [HttpGet]
        public async Task<IActionResult> EditMember(int Id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdateAsync(Id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member Not Found !";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }



        //Post :: BaseURL /Members / Edit/ {Member} => submit Edit Form 

        [HttpPost]
        public async Task<IActionResult> EditMember([FromRoute]int id, MemberToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _memberService.UpdateMemberAsync(id, model, ct);

            if (result)
            {


                TempData["SuccessMessage"] = "Member Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {


                TempData["ErrorMessage"] = "Failed To Update Member";

                return View(model);
            }

        }



        #endregion

        #region Delete :
        //Get :: BaseURL/ Members /Delete/{id} => show Validation Page 
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsByIdAsync(id, ct);

            if (member is null)
            {
                TempData["ErrorMessage"] = " Member Not Found ";

                return RedirectToAction(nameof(Index));
            }
            return View();

        }
   
                [HttpPost]
                public async Task<IActionResult> DeleteConfirmed([FromRoute] int id , CancellationToken ct)
                {
                    var result = await _memberService.DeleteMemberAsync(id, ct);

                    if (result)
                        TempData["SuccessMessage"] = "Member Deleted Successfully";
                    else
                        TempData["ErrorMessage"] = "Failed To Delete Member";
                    return RedirectToAction(nameof(Index));
                }



 
        #endregion
    }
}
