using EComm_Prac1Proj.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using EComm_Prac1Proj.Models;
using Microsoft.AspNetCore.Authorization;
using EComm_Prac1Proj.Utilities;

namespace EComm_Prac1Proj.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles =SD.Role_Admin + "," +  SD.Role_Employee)]
    public class CoverTypeController : Controller
    {
        private readonly IUnitofWork _unitofWork;

        public CoverTypeController(IUnitofWork unitofWork)
        {
            _unitofWork = unitofWork;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Upsert(int? id)
        {
            CoverType coverType = new CoverType();

            if (id == null) return View(coverType);

            coverType = _unitofWork.CoverType.Get(id.GetValueOrDefault());
            if (coverType == null) return NotFound();

            return View(coverType);
        }

        [HttpPost]
        public IActionResult Upsert(CoverType coverType)
        {
            if (coverType == null) return BadRequest();
            if (!ModelState.IsValid) return View(coverType);

            if (coverType.Id == 0)
                _unitofWork.CoverType.Add(coverType);
            else
                _unitofWork.CoverType.Update(coverType);

            _unitofWork.Save();
            return RedirectToAction("Index");
        }

        #region Apis

        [HttpGet]
        public IActionResult GetAll() 
        {
            return Json(new { data = _unitofWork.CoverType.GetAll() });
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var coverTInDb = _unitofWork.CoverType.Get(id);
            if (coverTInDb == null)
            {
                return Json(new
                {
                    success = false, 
                    message = "Unable to delete data"
                });
            }

            _unitofWork.CoverType.Remove(coverTInDb);
            _unitofWork.Save();

            return Json(new
            {
                success = true,
                message = "Data deleted successfully"
            });
        }

        #endregion
    }
}