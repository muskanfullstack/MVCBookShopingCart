
using EComm_Prac1Proj.DataAccess.Repository.IRepository;
using EComm_Prac1Proj.Models;
using EComm_Prac1Proj.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EComm_Prac1Proj.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles =SD.Role_Admin)]
    public class CompanyController : Controller
    {
        private readonly IUnitofWork _unitofWork;
        public CompanyController(IUnitofWork unitofWork)
        {
           _unitofWork = unitofWork; 
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Upsert(int? id)
        {
            Company company=new Company();
            if (id == null) return View(company);
            company=_unitofWork.Company.Get(id.Value);
            if (company == null) return NotFound();
            return View(company);
        }

        [HttpPost]
        public IActionResult Upsert(Company company)
        {
            if (company == null) return NotFound();
            if (!ModelState.IsValid) return View(company);
            if(company.Id==0)
                _unitofWork.Company.Add(company);
            else
                _unitofWork.Company.Update(company);
            _unitofWork.Save();
            return RedirectToAction(nameof(Index));

        }
        #region APIS
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var comapnyInDb = _unitofWork.Company.Get(id);
            if(comapnyInDb == null)
                return Json(new
                {
                    success = false,
                    message = "unable to delete data"
                });
            _unitofWork.Company.Remove(comapnyInDb);
            _unitofWork.Save();

            return Json(new
            {
                success = true,
                message = "data deleted successfully"
            });


        }



        [HttpGet] 
        public IActionResult GetAll()
        {
            return Json(new { data = _unitofWork.Company.GetAll() });
        }
        #endregion
    }
}
