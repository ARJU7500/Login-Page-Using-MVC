using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using mvcProject.Dtos;
using mvcProject.Models;
using System.Threading.Tasks;

namespace mvcProject.Controllers
{
    public class AuthController(AppDbContext appDbContext) : Controller
    {
        public IActionResult Login()
        {
            ViewBag.SucessMessage= TempData["SucesMgs"];
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }
        public async Task<IActionResult> LoginUser(UserMasterDto userMasterDto)
        {
            var validationMessage = ValidateLoginUser(userMasterDto);

            if (validationMessage != null)
            {
                ViewBag.ErrorMessage = validationMessage;
                return View("Login");
            }

            var isUserExits = await appDbContext.UserMaster.FirstOrDefaultAsync(u => u.Email == userMasterDto.Email);
            if (isUserExits == null)
            {
                ViewBag.ErrorMessage = "Email address not exits. please register first.";
                return View("Login");
            }
            if (userMasterDto.Password!= isUserExits.Password)
            {
                ViewBag.ErrorMessage = "Wrong Password Please try agian.";
                return View("Login");
            }
            ViewBag.SucessMessage = "Congresstulation login sucessfully";
            return RedirectToAction("Index","DashBoard");
        }

        private string ValidateLoginUser(UserMasterDto userMasterDto)
        {
            if (userMasterDto == null)
            {
                return "UserName data is required";
            }

            if (string.IsNullOrWhiteSpace(userMasterDto.Email))
            {
                return "Email is required";
            }

            if (string.IsNullOrWhiteSpace(userMasterDto.Password))
            {
                return "Password is required";
            }

            // Email format validation

            // Password length validation
            if (userMasterDto.Password.Length < 8)
            {
                return "Password must be at least 8 characters";
            }

            return null;
        }
        private string ValidateUser(UserMasterDto userMasterDto)
        {
            if (userMasterDto == null)
            {
                return "UserName data is required";
            }

            if (string.IsNullOrWhiteSpace(userMasterDto.UserName))
            {
                return "Username is required";
            }

            if (string.IsNullOrWhiteSpace(userMasterDto.Email))
            {
                return "Email is required";
            }

            if (string.IsNullOrWhiteSpace(userMasterDto.Password))
            {
                return "Password is required";
            }

            // Email format validation

            // Password length validation
            if (userMasterDto.Password.Length < 8)
            {
                return "Password must be at least 8 characters";
            }
            // At least 1 capital letter
            if (!userMasterDto.Password.Any(char.IsUpper))
            {
                return "Password must contain at least 1 capital letter";
            }

            // At least 1 small letter
            if (!userMasterDto.Password.Any(char.IsLower))
            {
                return "Password must contain at least 1 small letter";
            }

            // At least 1 number
            if (!userMasterDto.Password.Any(char.IsDigit))
            {
                return "Password must contain at least 1 number";
            }

            // At least 1 special character
            if (!userMasterDto.Password.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                return "Password must contain at least 1 special character";
            }

            return null;
        }
        public async Task<IActionResult> CreateUser(UserMasterDto userMasterDto)
        {
            //if(userMasterDto==null || string.IsNullOrEmpty(userMasterDto.UserName) || string.IsNullOrEmpty(userMasterDto.Email) || string.IsNullOrEmpty(userMasterDto.Password))
            //{
            //    ViewBag.ErrorMessage = "please fill all details";
            //    return View("Register");
            //}
            var validationMessage = ValidateUser(userMasterDto);

            if (validationMessage != null)
            {
                ViewBag.ErrorMessage = validationMessage;
                return View("Register");
            }
            var exitingEmail = await appDbContext.UserMaster.FirstOrDefaultAsync(e => e.Email == userMasterDto.Email);
            if (exitingEmail == null)
            {
                var newUser = new UserMaster
                {
                    UserName = userMasterDto.UserName,
                    Email = userMasterDto.Email,
                    Password = userMasterDto.Password
                };
                appDbContext.UserMaster.Add(newUser);
                await appDbContext.SaveChangesAsync();
            }
            else
            {
                ViewBag.ErrorMessage = "User Already Exits With Same Email address. please use diffrent Email address";
                return View("Register");
            }
            TempData["SucesMgs"] = "Congretulation🥳🥳🎉🎊 User Create Sucessfully. Please login.";
                return RedirectToAction("Login");

        }
    }
}
