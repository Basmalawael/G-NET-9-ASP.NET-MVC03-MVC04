using GymManagement.BLL.ViewModel.AccountLogin;
using GymManagement.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace MVC_4____5.Controllers
{
    public class AccountController : Controller
    {
        #region Connection 
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
      //  private readonly ILogger _logger;
        public AccountController(UserManager<ApplicationUser> userManager ,
                                 SignInManager<ApplicationUser> signinmanager)
        //   , ILogger logger 
        {
            _userManager   = userManager;
            _signInManager = signinmanager;
          //  _logger = logger;
        }

        #endregion



        #region Get:
        //Get :: EmptyForm
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        #endregion

        #region Post:
        //Post :: SignIn
        [HttpPost]
        public async Task<IActionResult> Login (LoginViewModel model )
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            // في حاله انه ب Null
            if (user == null)
            {
                ModelState.AddModelError("InVaildLogin" , "Invaild Email Or Password");

                return View(model);
            }

            // في يوزر بقا هنعمل SignIn 
            var result = await _signInManager.PasswordSignInAsync(user , model.Password , model.RememberMe , false);

            if (result.Succeeded)
            {
               // _logger.LogInformation($"User: {user.UserName} Logged In");
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            else if (result.IsLockedOut)
            {
              //  _logger.LogWarning($"User : {user.UserName} Locked Out");
                ModelState.AddModelError("InVaildLogin" , "This account Locked Out , Try again Later");
                return View(model);
            }

            else
            {
                ModelState.AddModelError("InVaildLogin", "Invaild Email Or Password");
                return View(model);
            }
        
        }

        #endregion

        #region Logout:
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }


        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        #endregion
    }
}
