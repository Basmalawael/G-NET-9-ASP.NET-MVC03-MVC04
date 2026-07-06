using GymManagement.BLL.Service.Interface;
using GymManagement.BLL.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GymManagement.PL.Controllers
{
    [Route("Members/[action]")]
    [Authorize(Roles = "SuperAdmin")]
    public class MembersController : Controller
    {
        //Member Service :
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;
        public MembersController(IMemberService memberService , IAttachmentService attachmentService)
        {
            _memberService = memberService;
            _attachmentService= attachmentService;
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

        // Action To Get MemberPhoto:
        [HttpGet]
        public async Task<IActionResult> Picture(int id)
        {
            var member = await _memberService.GetMemberDetailsByIdAsync(id);
            if (member is null || string.IsNullOrWhiteSpace(member.Photo))
                return NotFound();
            var result = _attachmentService.GetFile(member.Photo ,"MembrtPhoto");

            if (result is null) return null;
            return File(result.Value.stream , result.Value.contantType);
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
        [Route("/Members/Create")]
        public IActionResult Create()
            => View();


        //Post :: BaseURL /Members /Create /{Member}  => Submit Form 
        //Create Member :

        [HttpPost]
        [Route("/Members/CreateMember")]
        public async Task<IActionResult> CreateMember(CreateMemberViewModel model, CancellationToken ct)
        {
            //Check ModelStats
            if (!ModelState.IsValid)
            {
                return View("Create", model); // لو في خطأ validation يرجع لصفحة الـ Create
            }

            var result = await _memberService.CreateMemberAsync(model, ct); //True 

            if (result.success)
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

            if (result.success)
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
        [HttpGet]
        public async Task<IActionResult>Delete(int id)
        {
            var member = await _memberService.GetMemberDetailsByIdAsync(id);

            if (member is null)
            {
                TempData["ErrorMessage"] = " Member Not Found ";

                return RedirectToAction(nameof(Index));
            }
            return View();

        }
   
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id )
        {
           var result = await _memberService.DeleteMemberAsync(id);

            if (result.success)
                TempData["SuccessMessage"] = "Member Deleted Successfully";
            else
                 TempData["ErrorMessage"] = "Failed To Delete Member";
                   return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}
