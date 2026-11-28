using EComm_Prac1Proj.DataAccess.Repository.IRepository;
using EComm_Prac1Proj.Models;
using EComm_Prac1Proj.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EComm_Prac1Proj.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles =SD.Role_Admin + "," + SD.Role_Employee)]
    public class CategoryController : Controller
    {
        private readonly IUnitofWork _unitofWork;
        public CategoryController(IUnitofWork unitofWork)
        {
            _unitofWork = unitofWork;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var catgorylist = _unitofWork.Category.GetAll();
            return Json(new {data=catgorylist});
        }
       public IActionResult Upsert(int?id)
        {
           Category category=new Category();

            if (id == null) return View(category);
            category=_unitofWork.Category.Get(id.GetValueOrDefault());
            if (category == null) return NotFound();
            return View(category);


        }
        [HttpPost]

        public IActionResult Upsert(Category category)
        {
            if(category == null) return NotFound();
            if (!ModelState.IsValid) return View(category);
            if(category.Id==0)
                _unitofWork.Category.Add(category);
            else
            
                _unitofWork.Category.Update(category);
            _unitofWork.Save();
            return RedirectToAction("Index");
            
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var CategoryInDb = _unitofWork.Category.Get(id);
            if (CategoryInDb == null)
                return Json(new
                {
                    success=false,
                    message="unable to delete data"
                });
            _unitofWork.Category.Remove(CategoryInDb);
            _unitofWork.Save();

            return Json(new
            {
                success = true,
                message="data deleted successfully"
            });
            
            
        }

    }
}
