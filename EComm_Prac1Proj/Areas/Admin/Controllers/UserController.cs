using EComm_Prac1Proj.Data;
using EComm_Prac1Proj.DataAccess.Repository.IRepository;
using EComm_Prac1Proj.Models;
using EComm_Prac1Proj.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EComm_Prac1Proj.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class UserController : Controller
    {
        private readonly IUnitofWork _unitofWork;
        private readonly ApplicationDbContext _context;

        public UserController(IUnitofWork unitofWork, ApplicationDbContext context)
        {
            _unitofWork = unitofWork;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        #region Apis
        [HttpGet]
        public IActionResult GetAll()
        {
            var UserList = _context.ApplicationUsers.ToList();
            var roleList = _context.Roles.ToList();
            var RoleUser = _context.UserRoles.ToList();

            foreach (var user in UserList)
            {
                var roleId = RoleUser.FirstOrDefault(u => u.UserId == user.Id)?.RoleId;
                user.Role = roleList.FirstOrDefault(r => r.Id == roleId)?.Name ?? "None";

                if (user.CompanyId == null || user.CompanyId == 0)
                {
                    user.Company = new Company()
                    {
                        Name = ""
                    };
                }
                else
                {
                    var company = _unitofWork.Company.Get(user.CompanyId.Value);
                    user.Company = new Company()
                    {
                        Name = company?.Name ?? ""
                    };
                }
            }

            // Remove Admin Role user(s) from list
            UserList.RemoveAll(u => u.Role == SD.Role_Admin);

            return Json(new { data = UserList });
        }

        [HttpPost]
        public IActionResult LockUnlock([FromBody] string id)
        {
            bool isLocked = false;
            var userInDb = _context.ApplicationUsers.FirstOrDefault(au => au.Id == id);
            if (userInDb == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Unable to Lock and Unlock User"
                });
            }

            if (userInDb.LockoutEnd != null && userInDb.LockoutEnd > DateTime.Now)
            {
                userInDb.LockoutEnd = DateTime.Now;
                isLocked = false;
            }
            else
            {
                userInDb.LockoutEnd = DateTime.Now.AddYears(100);
                isLocked = true;
            }

            _context.SaveChanges();
            return Json(new
            {
                success = true,
                message = isLocked ? "User locked successfully" : "User unlocked successfully"
            });
        }
        #endregion
    }
}