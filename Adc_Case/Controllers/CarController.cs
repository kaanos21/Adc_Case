using Acd_Case_Business.Dtos.CarDtos;
using Acd_Case_Business.Interfaces;
using Acd_Case_Business.Services;
using Acd_Case_Data.Repositories.Methods;
using Adc_Case_Web_UI.Filters;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Adc_Case_Web_UI.Controllers
{
    public class CarController : Controller
    {
        private readonly ICarServices _carServices;

        public CarController()
        {
            var carRepository = new CarRepositories(
                System.Configuration.ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString
            );
            _carServices = new CarService(carRepository);
        }
        [AllowAnonymous]
        public async Task<ActionResult> Index()
        {
            var cars = await _carServices.GetAllAsync();
            return View(cars.ToList());
        }

        [JwtAuthorize(Roles = "Admin")]
        public ActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [JwtAuthorize(Roles = "Admin")]
        public async Task<ActionResult> Add(AddBasicCarDto dto)
        {
            try
            {
                await _carServices.AddBasicAsync(dto);
                ViewBag.Message = "Araç başarıyla eklendi!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Hata: " + ex.Message;
                return View(dto);
            }
        }

        [JwtAuthorize(Roles = "User")]
        public ActionResult AddDetails(int id)
        {
            ViewBag.CarId = id;
            return View();
        }

        [HttpPost]
        [JwtAuthorize(Roles = "User")]
        public async Task<ActionResult> AddDetails(AddDetailCarDto dto)
        {
            try
            {
                // Virgül kullanılmışsa nokta ile değiştir
                dto.ActiveWorkingTime = decimal.Parse(dto.ActiveWorkingTime.ToString().Replace(',', '.'), CultureInfo.InvariantCulture);
                dto.MaintananceTime = decimal.Parse(dto.MaintananceTime.ToString().Replace(',', '.'), CultureInfo.InvariantCulture);

                await _carServices.AddDetailsAsync(dto);
                ViewBag.Message = "Çalışma detayları başarıyla eklendi!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Hata: " + ex.Message;
                return View(dto);
            }
        }


        public async Task<ActionResult> Edit(int id)
        {
            var car = await _carServices.GetByIdAsync(id);
            if (car == null)
                return HttpNotFound();

            return View(car);
        }

        [HttpPost]
        public async Task<ActionResult> Edit(UpdateCarDto dto)
        {
            try
            {
                await _carServices.UpdateAsync(dto);
                ViewBag.Message = "Araç bilgileri güncellendi!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Hata: " + ex.Message;
                return View(dto);
            }
        }


        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _carServices.DeleteAsync(id);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Hata: " + ex.Message;
                return RedirectToAction("Index");
            }
        }


        public async Task<ActionResult> GetAllCars()
        {
            var result = await _carServices.GetAllAsync();
            return View(result.ToList());
        }

        [JwtAuthorize(Roles = "Admin")]
        public async Task<ActionResult> ActivePercentCars()
        {
            var result = await _carServices.GetActiveTimePercentAsync();
            return View(result);
        }

        [JwtAuthorize(Roles = "Admin")]
        public async Task<ActionResult> IdlePercentCars()
        {
            var result = await _carServices.GetIdleTimePercentAsync();
            return View(result);
        }

        
    }
}
