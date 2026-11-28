using EComm_Prac1Proj.DataAccess.Repository.IRepository;
using EComm_Prac1Proj.Models.ViewModels;
using EComm_Prac1Proj.Models;
using EComm_Prac1Proj.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace EComm_Prac1Proj.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles =SD.Role_Admin+","+SD.Role_Employee)]
    public class ProductController : Controller
    {
        private readonly IUnitofWork _unitofWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public ProductController(IUnitofWork unitofWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitofWork = unitofWork;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Upsert(int? id)
        {
            ProductVm productVm = new ProductVm()
            {
                Product = new Product(),
                CategoryList = _unitofWork.Category.GetAll().Select(cl => new SelectListItem()
                {
                    Text = cl.Name,
                    Value = cl.Id.ToString()

                }),
                CoverTypeList = _unitofWork.CoverType.GetAll().Select(ct => new SelectListItem()
                {
                    Text = ct.Name,
                    Value = ct.Id.ToString()
                })
            };

            if (id == null) return View(productVm);
            productVm.Product = _unitofWork.Product.Get(id.Value);
            if (productVm.Product == null) return NotFound();
            return View(productVm);

        }

        [HttpPost]
        public IActionResult Upsert(ProductVm productVm)
        {
            if (ModelState.IsValid)
            {
                var webRootPath = _webHostEnvironment.WebRootPath;
                var files = HttpContext.Request.Form.Files;

                if (files.Count() > 0)
                {
                    var fileName = Guid.NewGuid().ToString(); // Fixed casing (capital N)
                    var extension = Path.GetExtension(files[0].FileName);
                    var upload = Path.Combine(webRootPath, @"images\products");



                    if (productVm.Product.Id != 0)
                    {
                        var fileExist = _unitofWork.Product.Get(productVm.Product.Id).ImageUrl;
                        productVm.Product.ImageUrl = fileExist;
                    }

                    if (productVm.Product.ImageUrl != null)
                    {
                        var imagePath = Path.Combine(webRootPath, productVm.Product.ImageUrl.Trim('\\'));
                        if (System.IO.File.Exists(imagePath))
                        {
                            System.IO.File.Delete(imagePath);
                        }
                    }

                    using (var fileStream = new FileStream(Path.Combine(upload, fileName + extension), FileMode.Create))
                    {
                        files[0].CopyTo(fileStream);
                    }

                    productVm.Product.ImageUrl = @"\images\products\" + fileName + extension;

                }

                if (productVm.Product.Id != 0)
                {
                    var ImageExist = _unitofWork.Product.Get(productVm.Product.Id).ImageUrl;
                    productVm.Product.ImageUrl = ImageExist;

                }
                if (productVm.Product.Id == 0)
                    _unitofWork.Product.Add(productVm.Product);
                else
                    _unitofWork.Product.Update(productVm.Product);
                _unitofWork.Save();
                return RedirectToAction("Index");
            }

            else
            {
                productVm = new ProductVm()
                {
                    Product = new Product(),
                    CategoryList = _unitofWork.Category.GetAll().Select(cl => new SelectListItem()
                    {
                        Text = cl.Name,
                        Value = cl.Id.ToString()

                    }),
                    CoverTypeList = _unitofWork.CoverType.GetAll().Select(ct => new SelectListItem()
                    {
                        Text = ct.Name,
                        Value = ct.Id.ToString()
                    })



                };

                if(productVm.Product.Id != 0)
                {
                    productVm.Product = _unitofWork.Product.Get(productVm.Product.Id);
                    if(productVm.Product.Id == null) return NotFound();
                }
                return View(productVm);







    }

    }


        public IActionResult Index()
        {
            return View();
        }

        #region Api
        [HttpGet]
        public IActionResult GetAll()
        {
            return Json(new {data=_unitofWork.Product.GetAll()});
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var ProductExist=_unitofWork.Product.Get(id);
            if(ProductExist == null) 
                return Json(new {success=false, message="unable to delte data"});
            var WebRootPath = _webHostEnvironment.WebRootPath;
            var imagePath = Path.Combine(WebRootPath, ProductExist.ImageUrl.Trim('\\'));
            if (System.IO.File.Exists(imagePath))
            {
                System.IO.File.Delete(imagePath);
            }
            _unitofWork.Product.Remove(ProductExist);
            _unitofWork.Save();
            return Json(new { success = true, message = "data deleted successfully" });



        }
        #endregion
    }
}
