using EComm_Prac1Proj.DataAccess.Repository.IRepository;
using EComm_Prac1Proj.Models;
using EComm_Prac1Proj.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;

namespace EComm_Prac1Proj.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly IUnitofWork _unitOfWork;

        public HomeController(IUnitofWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);///here we will et user id
            if(claims!=null)
            {
                var count = _unitOfWork.ShoppingCart.GetAll(sc => sc.ApplicationUserId == claims.Value).ToList().Count ;
                HttpContext.Session.SetInt32(SD.SS_CartSessionCount, count);
            }

            IEnumerable<Product> productList = _unitOfWork.Product.GetAll(IncludeProperties: "Category,CoverType");
            return View(productList);
        }
        public IActionResult Details(int id)
        {
             var claimsIdentity=(ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if(claims!=null)
            {
                var count=_unitOfWork.ShoppingCart.GetAll(sc=>sc.ApplicationUserId== claims.Value).ToList().Count ;
                HttpContext.Session.SetInt32(SD.SS_CartSessionCount, count);
            }
            var ProductInDb = _unitOfWork.Product.FirstOrDefault(p => p.Id == id, IncludeProperties: "Category,CoverType");
            if (ProductInDb == null) return NotFound();
            var shoppingCart = new ShoppingCart()
            {
                Product = ProductInDb,
                ProductId = id,
            };
            return View(shoppingCart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult Details(ShoppingCart shoppingCart)
        {
            shoppingCart.Id = 0;

            ModelState.Remove("ApplicationUserId");
            ModelState.Remove("ApplicationUser");
            ModelState.Remove("Product");

            if (ModelState.IsValid)
            {
                var claimsIdentity = (ClaimsIdentity)User.Identity;
                var claim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
                if (claim == null) return NotFound();

                shoppingCart.ApplicationUserId = claim.Value;
                var shoppingCartInDb = _unitOfWork.ShoppingCart.FirstOrDefault(
                    sc => sc.ApplicationUserId == claim.Value && sc.ProductId == shoppingCart.ProductId);

                if (shoppingCartInDb == null)
                    _unitOfWork.ShoppingCart.Add(shoppingCart);
                else
                    shoppingCartInDb.Count += shoppingCart.Count;

                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            else
            {
                var productInDb = _unitOfWork.Product.FirstOrDefault(
                    p => p.Id == shoppingCart.ProductId, IncludeProperties: "Category,CoverType");
                if (productInDb == null) return NotFound();

                var shoppingCartEdit = new ShoppingCart()
                {
                    Product = productInDb,
                    ProductId = shoppingCart.ProductId,
                    Count = shoppingCart.Count
                };
                return View(shoppingCartEdit);
            }
        }
    }
}