using Acd_Case_Business.Dtos.UserDtos;
using Acd_Case_Business.Interfaces;
using Acd_Case_Business.Services;
using Adc_Case_Web_UI.Filters;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Adc_Case_Web_UI.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserServices _userServices;

        public UserController()
        {
            var userRepository = new Acd_Case_Data.Repositories.Methods.UserRepositories(
                System.Configuration.ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString
            );
            _userServices = new UserServices(userRepository);
        }

        public ActionResult UserRegister()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> UserRegister(UserRegisterDto dto)
        {
            try
            {
                dto.Role = "User";
                await _userServices.RegisterUserAsync(dto);
                ViewBag.Message = "Kayıt başarılı!";
                return View();
            }
            catch (System.Exception ex)
            {
                ViewBag.Message = "Hata: " + ex.Message;
                return View(dto);
            }
        }

        public ActionResult AdminRegister()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> AdminRegister(UserRegisterDto dto)
        {
            try
            {
                dto.Role = "Admin";
                await _userServices.RegisterAdminAsync(dto);
                ViewBag.Message = "Admin kayıt başarılı!";
                return View();
            }
            catch (System.Exception ex)
            {
                ViewBag.Message = "Hata: " + ex.Message;
                return View(dto);
            }
        }

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Login(UserLoginDto dto)
        {
            try
            {
                var token = await _userServices.LoginAsync(dto);

                // Token'ı cookie'ye yaz
                var cookie = new HttpCookie("AuthToken", token)
                {
                    HttpOnly = true,
                    Secure = Request.IsSecureConnection,
                    Expires = DateTime.Now.AddHours(1) 
                };
                Response.Cookies.Add(cookie);

                ViewBag.Message = "Giriş başarılı!";
                return RedirectToAction("Index", "Car");
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Giriş başarısız: " + ex.Message;
                return View(dto);
            }
        }

        [JwtAuthorize(Roles = "Admin")] 
        public async Task<ActionResult> GetAllUserInformation()
        {
            var result = await _userServices.GetUsersAsync();
            return View(result.ToList());
        }
        [HttpPost]
        public ActionResult Logout()
        {
            if (Request.Cookies["AuthToken"] != null)
            {
                var cookie = new HttpCookie("AuthToken")
                {
                    Expires = DateTime.Now.AddDays(-1), 
                    HttpOnly = true,
                    Secure = Request.IsSecureConnection,
                    Path = "/" 
                };
                Response.Cookies.Add(cookie);
            }

            Session.Clear();
            return RedirectToAction("Index", "Car");
        }


    }
}
